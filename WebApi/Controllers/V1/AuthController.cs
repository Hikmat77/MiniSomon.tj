using Asp.Versioning;
using Application.DTOs.auth;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;

namespace WebAPI.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var response = await authService.RegisterAsync(request);
        if (response.StatusCode == System.Net.HttpStatusCode.Created && response.Data is not null)
        {
            return CreatedAtRoute(
                "GetUserById",
                new { id = response.Data.UserId },
                response);
        }

        return StatusCode((int)response.StatusCode, response);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(LoginRequest request)
    {
        var response = await authService.LoginAsync(request);
        return StatusCode((int)response.StatusCode, response);
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logged out. Remove the token on the client." });
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        var response = await authService.ForgotPasswordAsync(request);
        return StatusCode((int)response.StatusCode, response);
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        var response = await authService.ResetPasswordAsync(request);
        return StatusCode((int)response.StatusCode, response);
    }
}