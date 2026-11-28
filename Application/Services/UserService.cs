using System.Net;
using System.Security.Cryptography;
using System.Text;
using Application.DTOs.users;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    private IUserRepository repository = userRepository;

    public async Task<ApiResponse<string>> AddUserAsync(CreateUserDto request)
    {
        if (IsInvalid(request.FullName, request.Phone, request.Email, request.Password))
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "FullName, Phone, Email and Password are required.");
        }
        var user = new User()
        {
            FullName = request.FullName.Trim(),
            Phone = request.Phone.Trim(),
            Email = request.Email.Trim(),
            Password = HashPassword(request.Password)
        };
        var res = await repository.AddUserAsync(user);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.Created, "Added!")
        : new ApiResponse<string>(HttpStatusCode.InternalServerError, "Not added.");
    }

    public async Task<ApiResponse<string>> UpdateUserAsync(int id, UpdateUserDto request)
    {
        if (IsInvalid(request.FullName, request.Phone, request.Email, request.Password))
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "FullName, Phone, Email and Password are required.");
        }
        var user = new User()
        {
            Id = id,
            FullName = request.FullName.Trim(),
            Phone = request.Phone.Trim(),
            Email = request.Email.Trim(),
            Password = HashPassword(request.Password)
        };
        var res = await repository.UpdateUserAsync(user);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.OK, "Updated!")
        : new ApiResponse<string>(HttpStatusCode.NotFound, "User not found.");
    }

    public async Task<ApiResponse<string>> DeleteUserAsync(int id)
    {
        var res = await repository.DeleteUserAsync(id);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.OK, "Deleted!")
        : new ApiResponse<string>(HttpStatusCode.NotFound, "User not found.");
    }

    public async Task<ApiResponse<UserDto>> GetUserAsync(int id)
    {
        var user = await repository.GetUserAsync(id);
        if (user == null)
        {
            return new ApiResponse<UserDto>(HttpStatusCode.NotFound, "User not found.");
        }
        var res = new UserDto()
        {
            Id = user.Id,
            FullName = user.FullName,
            Phone = user.Phone,
            Email = user.Email
        };
        return new ApiResponse<UserDto>(HttpStatusCode.OK, "User with given id.", res);
    }

    public async Task<ApiResponse<List<UserDto>>> GetUsersAsync()
    {
        var users = await repository.GetUsersAsync();
        var res = users.Select(x => new UserDto()
        {
            Id = x.Id,
            FullName = x.FullName,
            Phone = x.Phone,
            Email = x.Email
        }).ToList();
        return new ApiResponse<List<UserDto>>(HttpStatusCode.OK, "List of users.", res);
    }

    private bool IsInvalid(string fullName, string phone, string email, string password)
    {
        return string.IsNullOrWhiteSpace(fullName)
            || string.IsNullOrWhiteSpace(phone)
            || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(password);
    }

    private string HashPassword(string password)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
    }
}
