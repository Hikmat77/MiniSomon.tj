using Application.DTOs.users;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController(
    IUserService userService,
    ILogger<UsersController> logger) : ControllerBase
{
    private IUserService service = userService;
    private ILogger<UsersController> _logger = logger;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<PagedResponse<UserDto>> GetUsers([FromQuery] PaginationParameters pagination)
    {
        _logger.LogInformation("GET api/Users {date}", DateTime.Now);
        var res = await service.GetUsersAsync(pagination);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("{id:int}", Name = "GetUserById")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(int id)
    {
        if (!CanManageUser(id))
        {
            return Forbid();
        }
        _logger.LogInformation("GET api/Users/{id} {date}", id, DateTime.Now);
        var res = await service.GetUserAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> AddUser(CreateUserDto request)
    {
        _logger.LogInformation("POST api/Users {date}", DateTime.Now);
        var res = await service.AddUserAsync(request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<string>>> UpdateUser(int id, UpdateUserDto request)
    {
        if (!CanManageUser(id))
        {
            return Forbid();
        }
        _logger.LogInformation("PUT api/Users/{id} {date}", id, DateTime.Now);
        var res = await service.UpdateUserAsync(id, request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<string>>> DeleteUser(int id)
    {
        if (!CanManageUser(id))
        {
            return Forbid();
        }
        _logger.LogInformation("DELETE api/Users/{id} {date}", id, DateTime.Now);
        var res = await service.DeleteUserAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    private bool CanManageUser(int id)
    {
        return User.IsInRole("Admin")
            || (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) && userId == id);
    }
}
