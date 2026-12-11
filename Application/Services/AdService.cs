using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using System.Net;
using Application.DTOs.ads;
using Application.DTOs.categories;
using Application.DTOs.users;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Enum;
using Domain.Filters;
using Domain.Interfaces;

namespace Application.Services;

public class AdService(
    IAdRepository adRepository,
    IUserRepository userRepository,
    ICategoryRepository categoryRepository,
    IMemoryCache memoryCache) : IAdService
{
    private readonly IMemoryCache _cache = memoryCache;
    private IAdRepository repository = adRepository;
    private IUserRepository _userRepository = userRepository;
    private ICategoryRepository _categoryRepository = categoryRepository;

    public async Task<ApiResponse<string>> AddAdAsync(CreateAdDto request)
    {
        if (IsInvalid(request.Title, request.Description, request.Location, request.Price))
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Title, Description and Location are required. Price cannot be negative.");
        }
        var user = await _userRepository.GetUserAsync(request.UserId);
        if (user == null)
        {
            return new ApiResponse<string>(HttpStatusCode.NotFound, "User not found.");
        }
        var category = await _categoryRepository.GetCategoryAsync(request.CategoryId);
        if (category == null)
        {
            return new ApiResponse<string>(HttpStatusCode.NotFound, "Category not found.");
        }
        var ad = new Ad()
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price,
            Location = request.Location.Trim(),
            ImageUrl = request.ImageUrl,
            Status = AdStatus.Active.ToString(),
            UserId = request.UserId,
            CategoryId = request.CategoryId
        };
        var res = await repository.AddAdAsync(ad);
        _cache.Remove(CacheKeys.Version);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.Created, "Added!")
        : new ApiResponse<string>(HttpStatusCode.InternalServerError, "Not added.");
    }

    public async Task<ApiResponse<string>> UpdateAdAsync(int id, UpdateAdDto request, int? ownerUserId)
    {
        if (IsInvalid(request.Title, request.Description, request.Location, request.Price))
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Title, Description and Location are required. Price cannot be negative.");
        }
        var status = Enum.GetNames<AdStatus>().FirstOrDefault(x => x.Equals(request.Status, StringComparison.OrdinalIgnoreCase));
        if (status == null)
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Invalid status. Allowed: " + string.Join(", ", Enum.GetNames<AdStatus>()));
        }
        var category = await _categoryRepository.GetCategoryAsync(request.CategoryId);
        if (category == null)
        {
            return new ApiResponse<string>(HttpStatusCode.NotFound, "Category not found.");
        }
        var ad = new Ad()
        {
            Id = id,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price,
            Location = request.Location.Trim(),
            ImageUrl = request.ImageUrl,
            Status = status,
            CategoryId = request.CategoryId
        };
        var res = await repository.UpdateAdAsync(ad, ownerUserId);
        _cache.Remove(CacheKeys.Version);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.OK, "Updated!")
        : new ApiResponse<string>(HttpStatusCode.NotFound, "Ad not found.");
    }

    public async Task<ApiResponse<string>> DeleteAdAsync(int id, int? ownerUserId)
    {
        var res = await repository.DeleteAdAsync(id, ownerUserId);
        _cache.Remove(CacheKeys.Version);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.OK, "Deleted!")
        : new ApiResponse<string>(HttpStatusCode.NotFound, "Ad not found.");
    }

    public async Task<ApiResponse<AdDto>> GetAdAsync(int id)
    {
        var ad = await repository.GetAdAsync(id);
        if (ad == null)
        {
            return new ApiResponse<AdDto>(HttpStatusCode.NotFound, "Ad not found.");
        }
        await repository.IncreaseViewsAsync(id);
        ad.ViewsCount++;
        return new ApiResponse<AdDto>(HttpStatusCode.OK, "Ad with given id.", ToDto(ad));
    }

    public async Task<ApiResponse<int>> GetAdViewsAsync(int id)
    {
        var ad = await repository.GetAdAsync(id);
        if (ad == null)
        {
            return new ApiResponse<int>(HttpStatusCode.NotFound, "Ad not found.");
        }
        return new ApiResponse<int>(HttpStatusCode.OK, "Views count of the ad.", ad.ViewsCount);
    }

    public async Task<PagedResponse<AdDto>> GetAdsAsync(AdFilter filter)
    {
        var version = _cache.GetOrCreate(CacheKeys.Version, _ => Guid.NewGuid());
        var cacheKey = $"ad:getads:{version}:" + JsonSerializer.Serialize(new { filter });

        return (await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var ads = await repository.GetAdsAsync(filter);
            var items = ads.Items.Select(ToDto).ToList();
            return new PagedResponse<AdDto>(
                items,
                ads.TotalCount,
                ads.PageNumber,
                ads.PageSize,
                "List of ads.");
        }))!;
    }

    public async Task<PagedResponse<AdDto>> GetCategoryAdsAsync(int categoryId, AdFilter filter)
    {
        var category = await _categoryRepository.GetCategoryAsync(categoryId);
        if (category == null)
        {
            return new PagedResponse<AdDto>(HttpStatusCode.NotFound, "Category not found.");
        }
        filter.CategoryId = categoryId;
        return await GetAdsAsync(filter);
    }

    public async Task<PagedResponse<AdDto>> GetUserAdsAsync(int userId, AdFilter filter)
    {
        var user = await _userRepository.GetUserAsync(userId);
        if (user == null)
        {
            return new PagedResponse<AdDto>(HttpStatusCode.NotFound, "User not found.");
        }
        filter.UserId = userId;
        return await GetAdsAsync(filter);
    }

    private bool IsInvalid(string title, string description, string location, decimal price)
    {
        return string.IsNullOrWhiteSpace(title)
            || string.IsNullOrWhiteSpace(description)
            || string.IsNullOrWhiteSpace(location)
            || price < 0;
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
