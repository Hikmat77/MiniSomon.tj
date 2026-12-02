using Application.DTOs.users;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<string>> AddUserAsync(CreateUserDto request);
    Task<ApiResponse<string>> UpdateUserAsync(int id, UpdateUserDto request);
    Task<ApiResponse<string>> DeleteUserAsync(int id);
    Task<ApiResponse<UserDto>> GetUserAsync(int id);
    Task<PagedResponse<UserDto>> GetUsersAsync(PaginationParameters pagination);
}
