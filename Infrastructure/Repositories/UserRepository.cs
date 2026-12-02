using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(AppDbContext appDbContext) : IUserRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddUserAsync(User user)
    {
        _context.Users.Add(user);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (user is null)
        {
            return false;
        }

        _context.Users.Remove(user);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<User?> GetUserAsync(int id)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower());
    }

    public Task<int> GetAdminCountAsync()
    {
        return _context.Users.CountAsync(x => x.Role == "Admin");
    }

    public async Task<bool> UpdatePasswordAsync(int id, string passwordHash)
    {
        return await _context.Users
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Password, passwordHash)) > 0;
    }

    public async Task<PagedResult<User>> GetUsersAsync(PaginationParameters pagination)
    {
        var query = _context.Users.AsNoTracking().OrderBy(x => x.Id);
        var totalCount = await query.CountAsync();
        var skip = (int)Math.Min((long)(pagination.PageNumber - 1) * pagination.PageSize, int.MaxValue);
        var items = await query.Skip(skip).Take(pagination.PageSize).ToListAsync();

        return new PagedResult<User>(items, totalCount, pagination.PageNumber, pagination.PageSize);
    }

    public async Task<bool> UpdateUserAsync(User user)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(x => x.Id == user.Id);
        if (existingUser is null)
        {
            return false;
        }

        if (existingUser.FullName == user.FullName
            && existingUser.Phone == user.Phone
            && existingUser.Email == user.Email
            && existingUser.Password == user.Password)
        {
            return true;
        }

        existingUser.FullName = user.FullName;
        existingUser.Phone = user.Phone;
        existingUser.Email = user.Email;
        existingUser.Password = user.Password;
        return await _context.SaveChangesAsync() > 0;
    }
}
