using Application.DTOs.ads;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IAdService
{
    Task<ApiResponse<string>> AddAdAsync(CreateAdDto request);
    Task<ApiResponse<string>> UpdateAdAsync(int id, UpdateAdDto request);
    Task<ApiResponse<string>> DeleteAdAsync(int id);
    Task<ApiResponse<AdDto>> GetAdAsync(int id);
    Task<ApiResponse<int>> GetAdViewsAsync(int id);
    Task<PagedResponse<AdDto>> GetAdsAsync(AdFilter filter);
    Task<PagedResponse<AdDto>> GetCategoryAdsAsync(int categoryId, AdFilter filter);
    Task<PagedResponse<AdDto>> GetUserAdsAsync(int userId, AdFilter filter);
}
