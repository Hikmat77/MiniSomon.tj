using System.Net;
using Application.DTOs.auth;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;

namespace WebAPI.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordService passwordService,
    ITokenService tokenService) : IAuthService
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
        if (await userRepository.GetUserByEmailAsync(email) is not null)
        {
            return new ApiResponse<AuthResponse>(HttpStatusCode.Conflict, "Email is already registered.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Phone = request.Phone.Trim(),
            Email = email,
            Role = await userRepository.GetAdminCountAsync() == 0 ? "Admin" : "User"
        };
        user.Password = passwordService.Hash(user, request.Password);

        if (!await userRepository.AddUserAsync(user))
        {
            return new ApiResponse<AuthResponse>(HttpStatusCode.InternalServerError, "Registration failed.");
        }

        return new ApiResponse<AuthResponse>(
            HttpStatusCode.Created,
            "Registered successfully.",
            CreateResponse(user));
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await userRepository.GetUserByEmailAsync(request.Email.Trim());
        if (user is null || !passwordService.Verify(user, request.Password, out var needsRehash))
        {
            return new ApiResponse<AuthResponse>(HttpStatusCode.Unauthorized, "Invalid email or password.");
        }

        if (needsRehash)
        {
            user.Password = passwordService.Hash(user, request.Password);
            if (!await userRepository.UpdatePasswordAsync(user.Id, user.Password))
            {
                return new ApiResponse<AuthResponse>(HttpStatusCode.Unauthorized, "User account is no longer available.");
            }
        }

        return new ApiResponse<AuthResponse>(
            HttpStatusCode.OK,
            "Logged in successfully.",
            CreateResponse(user));
    }

    private AuthResponse CreateResponse(User user)
    {
        return new AuthResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            Token = tokenService.CreateToken(user)
        };
    }
}
