using System.Net;
using Application.DTOs.users;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Application.Services;

public class UserService(IUserRepository userRepository, UserManager<User> userManager) : IUserService
{
    private readonly IUserRepository repository = userRepository;
    private readonly UserManager<User> _userManager = userManager;

    public async Task<ApiResponse<string>> AddUserAsync(CreateUserDto request)
    {
        if (IsInvalid(request.FullName, request.Phone, request.Email, request.Password))
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "FullName, Phone, Email and Password are required.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var user = new User
        {
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
            Phone = request.Phone.Trim()
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code is "DuplicateUserName" or "DuplicateEmail"))
            {
                return new ApiResponse<string>(HttpStatusCode.Conflict, "Email is already registered.");
            }

            return new ApiResponse<string>(
                HttpStatusCode.BadRequest,
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "User");
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return new ApiResponse<string>(HttpStatusCode.InternalServerError, "Not added.");
        }

        return new ApiResponse<string>(HttpStatusCode.Created, "Added!");
    }

    public async Task<ApiResponse<string>> UpdateUserAsync(int id, UpdateUserDto request)
    {
        if (IsInvalid(request.FullName, request.Phone, request.Email, request.Password))
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "FullName, Phone, Email and Password are required.");
        }

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null)
        {
            return new ApiResponse<string>(HttpStatusCode.NotFound, "User not found.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing is not null && existing.Id != id)
        {
            return new ApiResponse<string>(HttpStatusCode.Conflict, "Email is already registered.");
        }

        user.FullName = request.FullName.Trim();
        user.Phone = request.Phone.Trim();
        user.Email = email;
        user.UserName = email;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return new ApiResponse<string>(
                HttpStatusCode.BadRequest,
                string.Join(" ", updateResult.Errors.Select(e => e.Description)));
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var passwordResult = await _userManager.ResetPasswordAsync(user, token, request.Password);
        if (!passwordResult.Succeeded)
        {
            return new ApiResponse<string>(
                HttpStatusCode.BadRequest,
                string.Join(" ", passwordResult.Errors.Select(e => e.Description)));
        }

        return new ApiResponse<string>(HttpStatusCode.OK, "Updated!");
    }

    public async Task<ApiResponse<string>> DeleteUserAsync(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null)
        {
            return new ApiResponse<string>(HttpStatusCode.NotFound, "User not found.");
        }

        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded
            ? new ApiResponse<string>(HttpStatusCode.OK, "Deleted!")
            : new ApiResponse<string>(HttpStatusCode.InternalServerError, "User was not deleted.");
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
            Email = user.Email ?? string.Empty
        };
        return new ApiResponse<UserDto>(HttpStatusCode.OK, "User with given id.", res);
    }

    public async Task<PagedResponse<UserDto>> GetUsersAsync(Domain.Filters.PaginationParameters pagination)
    {
        var users = await repository.GetUsersAsync(pagination);
        var res = users.Items.Select(x => new UserDto()
        {
            Id = x.Id,
            FullName = x.FullName,
            Phone = x.Phone,
            Email = x.Email ?? string.Empty
        }).ToList();
        return new PagedResponse<UserDto>(
            res,
            users.TotalCount,
            users.PageNumber,
            users.PageSize,
            "List of users.");
    }

    private static bool IsInvalid(string fullName, string phone, string email, string password)
    {
        return string.IsNullOrWhiteSpace(fullName)
            || string.IsNullOrWhiteSpace(phone)
            || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(password);
    }
}