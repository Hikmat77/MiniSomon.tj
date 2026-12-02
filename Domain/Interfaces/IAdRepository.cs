using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IAdRepository
{
    Task<bool> AddAdAsync(Ad ad);
    Task<bool> UpdateAdAsync(Ad ad, int? ownerUserId);
    Task<bool> DeleteAdAsync(int id, int? ownerUserId);
    Task<bool> IncreaseViewsAsync(int id);
    Task<Ad?> GetAdAsync(int id);
    Task<PagedResult<Ad>> GetAdsAsync(AdFilter filter);
}
