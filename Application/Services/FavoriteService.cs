using System.Net;
using Application.DTOs.ads;
using Application.DTOs.categories;
using Application.DTOs.users;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class FavoriteService(
    IFavoriteRepository favoriteRepository,
    IUserRepository userRepository,
    IAdRepository adRepository) : IFavoriteService
{
    private IFavoriteRepository repository = favoriteRepository;
    private IUserRepository _userRepository = userRepository;
    private IAdRepository _adRepository = adRepository;

    public async Task<ApiResponse<string>> AddFavoriteAsync(int adId, int userId)
    {
        var user = await _userRepository.GetUserAsync(userId);
        if (user == null)
        {
            return new ApiResponse<string>(HttpStatusCode.NotFound, "User not found.");
        }
        var ad = await _adRepository.GetAdAsync(adId);
        if (ad == null)
        {
            return new ApiResponse<string>(HttpStatusCode.NotFound, "Ad not found.");
        }
        var existing = await repository.GetFavoriteAsync(userId, adId);
        if (existing != null)
        {
            return new ApiResponse<string>(HttpStatusCode.Conflict, "Ad is already in favorites.");
        }
        var favorite = new Favorite()
        {
            UserId = userId,
            AdId = adId
        };
        var res = await repository.AddFavoriteAsync(favorite);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.Created, "Added!")
        : new ApiResponse<string>(HttpStatusCode.InternalServerError, "Not added.");
    }

    public async Task<ApiResponse<string>> DeleteFavoriteAsync(int adId, int userId)
    {
        var res = await repository.DeleteFavoriteAsync(userId, adId);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.OK, "Deleted!")
        : new ApiResponse<string>(HttpStatusCode.NotFound, "Favorite not found.");
    }

    public async Task<PagedResponse<AdDto>> GetUserFavoritesAsync(int userId, Domain.Filters.PaginationParameters pagination)
    {
        var user = await _userRepository.GetUserAsync(userId);
        if (user == null)
        {
            return new PagedResponse<AdDto>(HttpStatusCode.NotFound, "User not found.");
        }
        var ads = await repository.GetUserFavoriteAdsAsync(userId, pagination);
        var res = ads.Items.Select(ToDto).ToList();
        return new PagedResponse<AdDto>(
            res,
            ads.TotalCount,
            ads.PageNumber,
            ads.PageSize,
            "List of favorite ads of the user.");
    }

    public async Task<ApiResponse<int>> GetFavoritesCountAsync(int adId)
    {
        var ad = await _adRepository.GetAdAsync(adId);
        if (ad == null)
        {
            return new ApiResponse<int>(HttpStatusCode.NotFound, "Ad not found.");
        }
        var count = await repository.GetFavoritesCountAsync(adId);
        return new ApiResponse<int>(HttpStatusCode.OK, "Count of likes of the ad.", count);
    }

    private AdDto ToDto(Ad x)
    {
        return new AdDto()
        {
            Id = x.Id,
            Title = x.Title,
            Description = x.Description,
            Price = x.Price,
            Location = x.Location,
            ImageUrl = x.ImageUrl,
            ViewsCount = x.ViewsCount,
            Status = x.Status,
            UserId = x.UserId,
            CategoryId = x.CategoryId,
            CreatedAt = x.CreatedAt,
            User = x.User is null ? null : new UserDto()
            {
                Id = x.User.Id,
                FullName = x.User.FullName,
                Phone = x.User.Phone,
                Email = x.User.Email ?? string.Empty
            },
            Category = x.Category is null ? null : new CategoryDto()
            {
                Id = x.Category.Id,
                Name = x.Category.Name,
                Description = x.Category.Description
            }
        };
    }
}
