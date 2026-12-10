using Application.DTOs.categories;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<string>> AddCategoryAsync(CreateCategoryDto request);
    Task<ApiResponse<string>> UpdateCategoryAsync(int id, UpdateCategoryDto request);
    Task<ApiResponse<string>> DeleteCategoryAsync(int id);
    Task<ApiResponse<CategoryDto>> GetCategoryAsync(int id);
    Task<PagedResponse<CategoryDto>> GetCategoriesAsync(CategoryFilter filter);
}
