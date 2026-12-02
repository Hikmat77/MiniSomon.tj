using Application.DTOs.ads;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IFavoriteService
{
    Task<ApiResponse<string>> AddFavoriteAsync(int adId, int userId);
    Task<ApiResponse<string>> DeleteFavoriteAsync(int adId, int userId);
    Task<PagedResponse<AdDto>> GetUserFavoritesAsync(int userId, PaginationParameters pagination);
    Task<ApiResponse<int>> GetFavoritesCountAsync(int adId);
}
