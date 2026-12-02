using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IFavoriteRepository
{
    Task<bool> AddFavoriteAsync(Favorite favorite);
    Task<bool> DeleteFavoriteAsync(int userId, int adId);
    Task<Favorite?> GetFavoriteAsync(int userId, int adId);
    Task<PagedResult<Ad>> GetUserFavoriteAdsAsync(int userId, PaginationParameters pagination);
    Task<int> GetFavoritesCountAsync(int adId);
}
