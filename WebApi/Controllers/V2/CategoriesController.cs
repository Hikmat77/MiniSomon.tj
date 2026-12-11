using Asp.Versioning;
using Application.DTOs.categories;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Authorize]
[Route("api/v{version:apiVersion}/categories")]
public class CategoriesController(
    ICategoryService categoryService,
    ILogger<CategoriesController> logger) : ControllerBase
{
    private ICategoryService service = categoryService;
    private ILogger<CategoriesController> _logger = logger;

    [HttpGet]
    public async Task<PagedResponse<CategoryDto>> GetCategories([FromQuery] CategoryFilter filter)
    {
        _logger.LogInformation("GET categories {date}", DateTime.Now);
        var res = await service.GetCategoriesAsync(filter);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<CategoryDto>> GetCategory(int id)
    {
        _logger.LogInformation("GET categories/{id} {date}", id, DateTime.Now);
        var res = await service.GetCategoryAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> AddCategory(CreateCategoryDto request)
    {
        _logger.LogInformation("POST categories {date}", DateTime.Now);
        var res = await service.AddCategoryAsync(request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> UpdateCategory(int id, UpdateCategoryDto request)
    {
        _logger.LogInformation("PUT categories/{id} {date}", id, DateTime.Now);
        var res = await service.UpdateCategoryAsync(id, request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> DeleteCategory(int id)
    {
        _logger.LogInformation("DELETE categories/{id} {date}", id, DateTime.Now);
        var res = await service.DeleteCategoryAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }
}
