using Application.DTOs.users;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(
    IUserService userService,
    ILogger<UsersController> logger) : ControllerBase
{
    private IUserService service = userService;
    private ILogger<UsersController> _logger = logger;

    [HttpGet]
    public async Task<ApiResponse<List<UserDto>>> GetUsers()
    {
        _logger.LogInformation("GET api/Users {date}", DateTime.Now);
        var res = await service.GetUsersAsync();
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<UserDto>> GetUser(int id)
    {
        _logger.LogInformation("GET api/Users/{id} {date}", id, DateTime.Now);
        var res = await service.GetUserAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPost]
    public async Task<ApiResponse<string>> AddUser(CreateUserDto request)
    {
        _logger.LogInformation("POST api/Users {date}", DateTime.Now);
        var res = await service.AddUserAsync(request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<string>> UpdateUser(int id, UpdateUserDto request)
    {
        _logger.LogInformation("PUT api/Users/{id} {date}", id, DateTime.Now);
        var res = await service.UpdateUserAsync(id, request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<string>> DeleteUser(int id)
    {
        _logger.LogInformation("DELETE api/Users/{id} {date}", id, DateTime.Now);
        var res = await service.DeleteUserAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }
}
