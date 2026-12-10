using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(AppDbContext appDbContext) : IUserRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<User?> GetUserAsync(int id)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<PagedResult<User>> GetUsersAsync(PaginationParameters pagination)
    {
        var query = _context.Users.AsNoTracking().OrderBy(x => x.Id);
        var totalCount = await query.CountAsync();
        var skip = (int)Math.Min((long)(pagination.PageNumber - 1) * pagination.PageSize, int.MaxValue);
        var items = await query.Skip(skip).Take(pagination.PageSize).ToListAsync();

        return new PagedResult<User>(items, totalCount, pagination.PageNumber, pagination.PageSize);
    }
}