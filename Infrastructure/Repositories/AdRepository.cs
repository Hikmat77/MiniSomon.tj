using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AdRepository(AppDbContext appDbContext) : IAdRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddAdAsync(Ad ad)
    {
        _context.Ads.Add(ad);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAdAsync(int id, int? ownerUserId)
    {
        var ad = await _context.Ads.FirstOrDefaultAsync(x =>
            x.Id == id && (!ownerUserId.HasValue || x.UserId == ownerUserId.Value));
        if (ad is null)
        {
            return false;
        }

        _context.Ads.Remove(ad);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Ad?> GetAdAsync(int id)
    {
        return await _context.Ads
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<PagedResult<Ad>> GetAdsAsync(AdFilter filter)
    {
        var query = _context.Ads
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            var title = filter.Title.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Title, "%" + title + "%"));
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(x => x.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(x => x.Price <= filter.MaxPrice.Value);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == filter.CategoryId.Value);
        }

        if (filter.UserId.HasValue)
        {
            query = query.Where(x => x.UserId == filter.UserId.Value);
        }

        var order = filter.Order?.Trim().ToLower();
        query = order switch
        {
            "asc" => query.OrderBy(x => x.Price).ThenBy(x => x.Id),
            "desc" => query.OrderByDescending(x => x.Price).ThenByDescending(x => x.Id),
            _ => query.OrderByDescending(x => x.Id)
        };

        var totalCount = await query.CountAsync();
        var skip = (int)Math.Min((long)(filter.PageNumber - 1) * filter.PageSize, int.MaxValue);
        var items = await query
            .Skip(skip)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Ad>(items, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<bool> IncreaseViewsAsync(int id)
    {
        return await _context.Ads
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(x => x.SetProperty(a => a.ViewsCount, a => a.ViewsCount + 1)) > 0;
    }

    public async Task<bool> UpdateAdAsync(Ad ad, int? ownerUserId)
    {
        var existingAd = await _context.Ads.FirstOrDefaultAsync(x =>
            x.Id == ad.Id && (!ownerUserId.HasValue || x.UserId == ownerUserId.Value));
        if (existingAd is null)
        {
            return false;
        }

        if (existingAd.Title == ad.Title
            && existingAd.Description == ad.Description
            && existingAd.Price == ad.Price
            && existingAd.Location == ad.Location
            && existingAd.ImageUrl == ad.ImageUrl
            && existingAd.Status == ad.Status
            && existingAd.CategoryId == ad.CategoryId)
        {
            return true;
        }

        existingAd.Title = ad.Title;
        existingAd.Description = ad.Description;
        existingAd.Price = ad.Price;
        existingAd.Location = ad.Location;
        existingAd.ImageUrl = ad.ImageUrl;
        existingAd.Status = ad.Status;
        existingAd.CategoryId = ad.CategoryId;
        return await _context.SaveChangesAsync() > 0;
    }
}
