using Application.DTOs.users;
using Application.Responses;

namespace Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<string>> AddUserAsync(CreateUserDto request);
    Task<ApiResponse<string>> UpdateUserAsync(int id, UpdateUserDto request);
    Task<ApiResponse<string>> DeleteUserAsync(int id);
    Task<ApiResponse<UserDto>> GetUserAsync(int id);
    Task<ApiResponse<List<UserDto>>> GetUsersAsync();
}
