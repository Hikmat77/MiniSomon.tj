using Domain.Entities;

namespace Domain.Interfaces;

public interface IFavoriteRepository
{
    Task<bool> AddFavoriteAsync(Favorite favorite);
    Task<bool> DeleteFavoriteAsync(int userId, int adId);
    Task<Favorite?> GetFavoriteAsync(int userId, int adId);
    Task<List<Ad>> GetUserFavoriteAdsAsync(int userId);
    Task<int> GetFavoritesCountAsync(int adId);
}
