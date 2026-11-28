using Application.DTOs.ads;
using Application.Responses;

namespace Application.Interfaces;

public interface IFavoriteService
{
    Task<ApiResponse<string>> AddFavoriteAsync(int adId, int userId);
    Task<ApiResponse<string>> DeleteFavoriteAsync(int adId, int userId);
    Task<ApiResponse<List<AdDto>>> GetUserFavoritesAsync(int userId);
    Task<ApiResponse<int>> GetFavoritesCountAsync(int adId);
}
