using Domain.Entities;

namespace Domain.Interfaces;

public interface IUserRepository
{
    Task<bool> AddUserAsync(User user);
    Task<bool> UpdateUserAsync(User user);
    Task<bool> DeleteUserAsync(int id);
    Task<User?> GetUserAsync(int id);
    Task<List<User>> GetUsersAsync();
}
