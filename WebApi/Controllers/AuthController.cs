using Application.DTOs.auth;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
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
}
