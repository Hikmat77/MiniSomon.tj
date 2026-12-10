using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserAsync(int id);
    Task<PagedResult<User>> GetUsersAsync(PaginationParameters pagination);
}