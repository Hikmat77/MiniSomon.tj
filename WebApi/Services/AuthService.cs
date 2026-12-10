using System.Net;
using Application.DTOs.auth;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace WebAPI.Services;

public sealed class AuthService(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    ITokenService tokenService,
    IEmailSender emailSender,
    IConfiguration configuration) : IAuthService
{
    public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName)
            || string.IsNullOrWhiteSpace(request.Phone)
            || string.IsNullOrWhiteSpace(request.Email)
            || string.IsNullOrWhiteSpace(request.Password))
        {
            return new ApiResponse<AuthResponse>(HttpStatusCode.BadRequest, "Full name, phone, email and password are required.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var user = new User
        {
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
            Phone = request.Phone.Trim()
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code is "DuplicateUserName" or "DuplicateEmail"))
            {
                return new ApiResponse<AuthResponse>(HttpStatusCode.Conflict, "Email is already registered.");
            }

            return new ApiResponse<AuthResponse>(
                HttpStatusCode.BadRequest,
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        var roleResult = await userManager.AddToRoleAsync(user, "User");
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return new ApiResponse<AuthResponse>(HttpStatusCode.InternalServerError, "Registration failed.");
        }

        return new ApiResponse<AuthResponse>(
            HttpStatusCode.Created,
            "Registered successfully.",
            CreateResponse(user, ["User"]));
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            return new ApiResponse<AuthResponse>(HttpStatusCode.Unauthorized, "Invalid email or password.");
        }

        var result = await signInManager.CheckPasswordSignInAsync(
            user, request.Password, lockoutOnFailure: true);
        if (result.IsLockedOut)
        {
            return new ApiResponse<AuthResponse>(HttpStatusCode.Locked, "Account is locked. Try again later.");
        }
        if (!result.Succeeded)
        {
            return new ApiResponse<AuthResponse>(HttpStatusCode.Unauthorized, "Invalid email or password.");
        }

        var roles = await userManager.GetRolesAsync(user);
        return new ApiResponse<AuthResponse>(
            HttpStatusCode.OK,
            "Logged in successfully.",
            CreateResponse(user, roles));
    }

    public async Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        const string sameResponse = "If that email exists, a reset link has been sent.";

        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            return new ApiResponse<string>(HttpStatusCode.OK, sameResponse);
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var encoded = WebUtility.UrlEncode(token);
        var frontendBaseUrl = configuration["Frontend:BaseUrl"];
        var resetLink = $"{frontendBaseUrl}/reset-password?userId={user.Id}&token={encoded}";

        await emailSender.SendEmailAsync(
            user.Email!,
            "Reset your password",
            $"Click here to reset your password: <a href=\"{resetLink}\">{resetLink}</a>");

        return new ApiResponse<string>(HttpStatusCode.OK, sameResponse);
    }

    public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Invalid request.");
        }

        var result = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
        {
            return new ApiResponse<string>(
                HttpStatusCode.BadRequest,
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        return new ApiResponse<string>(HttpStatusCode.OK, "Password has been reset successfully.");
    }

    private AuthResponse CreateResponse(User user, IList<string> roles)
    {
        return new AuthResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? "User",
            Token = tokenService.CreateToken(user, roles)
        };
    }
}