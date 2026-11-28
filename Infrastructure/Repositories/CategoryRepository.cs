using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository(AppDbContext appDbContext) : ICategoryRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddCategoryAsync(Category category)
    {
        _context.Categories.Add(category);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category is null)
        {
            return false;
        }

        _context.Categories.Remove(category);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Category?> GetCategoryAsync(int id)
    {
        return await _context.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> HasAdsAsync(int categoryId)
    {
        return await _context.Ads.AnyAsync(x => x.CategoryId == categoryId);
    }

    public async Task<bool> UpdateCategoryAsync(Category category)
    {
        var existingCategory = await _context.Categories.FirstOrDefaultAsync(x => x.Id == category.Id);
        if (existingCategory is null)
        {
            return false;
        }

        if (existingCategory.Name == category.Name
            && existingCategory.Description == category.Description)
        {
            return true;
        }

        existingCategory.Name = category.Name;
        existingCategory.Description = category.Description;
        return await _context.SaveChangesAsync() > 0;
    }
}
