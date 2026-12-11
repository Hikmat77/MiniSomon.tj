using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using System.Net;
using Application.DTOs.categories;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;

namespace Application.Services;

public class CategoryService(ICategoryRepository categoryRepository, IMemoryCache memoryCache) : ICategoryService
{
    private readonly IMemoryCache _cache = memoryCache;
    private ICategoryRepository repository = categoryRepository;

    public async Task<ApiResponse<string>> AddCategoryAsync(CreateCategoryDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Name is required.");
        }
        var category = new Category()
        {
            Name = request.Name.Trim(),
            Description = request.Description
        };
        var res = await repository.AddCategoryAsync(category);
        _cache.Remove(CacheKeys.Version);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.Created, "Added!")
        : new ApiResponse<string>(HttpStatusCode.InternalServerError, "Not added.");
    }

    public async Task<ApiResponse<string>> UpdateCategoryAsync(int id, UpdateCategoryDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return new ApiResponse<string>(HttpStatusCode.BadRequest, "Name is required.");
        }
        var category = new Category()
        {
            Id = id,
            Name = request.Name.Trim(),
            Description = request.Description
        };
        var res = await repository.UpdateCategoryAsync(category);
        _cache.Remove(CacheKeys.Version);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.OK, "Updated!")
        : new ApiResponse<string>(HttpStatusCode.NotFound, "Category not found.");
    }

    public async Task<ApiResponse<string>> DeleteCategoryAsync(int id)
    {
        var category = await repository.GetCategoryAsync(id);
        if (category == null)
        {
            return new ApiResponse<string>(HttpStatusCode.NotFound, "Category not found.");
        }
        if (await repository.HasAdsAsync(id))
        {
            return new ApiResponse<string>(HttpStatusCode.Conflict, "Category has ads and cannot be deleted.");
        }
        var res = await repository.DeleteCategoryAsync(id);
        _cache.Remove(CacheKeys.Version);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.OK, "Deleted!")
        : new ApiResponse<string>(HttpStatusCode.InternalServerError, "Not deleted.");
    }

    public async Task<ApiResponse<CategoryDto>> GetCategoryAsync(int id)
    {
        var category = await repository.GetCategoryAsync(id);
        if (category == null)
        {
            return new ApiResponse<CategoryDto>(HttpStatusCode.NotFound, "Category not found.");
        }
        var res = new CategoryDto()
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };
        return new ApiResponse<CategoryDto>(HttpStatusCode.OK, "Category with given id.", res);
    }

    public async Task<PagedResponse<CategoryDto>> GetCategoriesAsync(CategoryFilter filter)
    {
        var version = _cache.GetOrCreate(CacheKeys.Version, _ => Guid.NewGuid());
        var cacheKey = $"category:getcategories:{version}:" + JsonSerializer.Serialize(new { filter });

        return (await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var categories = await repository.GetCategoriesAsync(filter);
            var items = categories.Items.Select(x => new CategoryDto()
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description
            }).ToList();

            return new PagedResponse<CategoryDto>(
                items,
                categories.TotalCount,
                categories.PageNumber,
                categories.PageSize,
                "List of categories.");
        }))!;
    }
}
