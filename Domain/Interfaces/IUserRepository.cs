using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IUserRepository
{
    Task<bool> AddUserAsync(User user);
    Task<bool> UpdateUserAsync(User user);
    Task<bool> DeleteUserAsync(int id);
    Task<User?> GetUserAsync(int id);
    Task<User?> GetUserByEmailAsync(string email);
    Task<int> GetAdminCountAsync();
    Task<bool> UpdatePasswordAsync(int id, string passwordHash);
    Task<PagedResult<User>> GetUsersAsync(PaginationParameters pagination);
}
