using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class FavoriteRepository(AppDbContext appDbContext) : IFavoriteRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddFavoriteAsync(Favorite favorite)
    {
        _context.Favorites.Add(favorite);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteFavoriteAsync(int userId, int adId)
    {
        var favorite = await _context.Favorites.FirstOrDefaultAsync(x => x.UserId == userId && x.AdId == adId);
        if (favorite is null)
        {
            return false;
        }

        _context.Favorites.Remove(favorite);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Favorite?> GetFavoriteAsync(int userId, int adId)
    {
        return await _context.Favorites
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId && x.AdId == adId);
    }

    public async Task<int> GetFavoritesCountAsync(int adId)
    {
        return await _context.Favorites.CountAsync(x => x.AdId == adId);
    }

    public async Task<PagedResult<Ad>> GetUserFavoriteAdsAsync(int userId, PaginationParameters pagination)
    {
        var query = _context.Ads
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Category)
            .Where(x => x.Favorites.Any(f => f.UserId == userId))
            .OrderByDescending(x => x.Id);
        var totalCount = await query.CountAsync();
        var skip = (int)Math.Min((long)(pagination.PageNumber - 1) * pagination.PageSize, int.MaxValue);
        var items = await query.Skip(skip).Take(pagination.PageSize).ToListAsync();

        return new PagedResult<Ad>(items, totalCount, pagination.PageNumber, pagination.PageSize);
    }
}
