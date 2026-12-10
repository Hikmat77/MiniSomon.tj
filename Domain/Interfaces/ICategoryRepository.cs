using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface ICategoryRepository
{
    Task<bool> AddCategoryAsync(Category category);
    Task<bool> UpdateCategoryAsync(Category category);
    Task<bool> DeleteCategoryAsync(int id);
    Task<bool> HasAdsAsync(int categoryId);
    Task<Category?> GetCategoryAsync(int id);
    Task<PagedResult<Category>> GetCategoriesAsync(CategoryFilter filter);
}
