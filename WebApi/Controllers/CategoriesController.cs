using Application.DTOs.categories;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(
    ICategoryService categoryService,
    ILogger<CategoriesController> logger) : ControllerBase
{
    private ICategoryService service = categoryService;
    private ILogger<CategoriesController> _logger = logger;

    [HttpGet]
    public async Task<ApiResponse<List<CategoryDto>>> GetCategories()
    {
        _logger.LogInformation("GET api/Categories {date}", DateTime.Now);
        var res = await service.GetCategoriesAsync();
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<CategoryDto>> GetCategory(int id)
    {
        _logger.LogInformation("GET api/Categories/{id} {date}", id, DateTime.Now);
        var res = await service.GetCategoryAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> AddCategory(CreateCategoryDto request)
    {
        _logger.LogInformation("POST api/Categories {date}", DateTime.Now);
        var res = await service.AddCategoryAsync(request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> UpdateCategory(int id, UpdateCategoryDto request)
    {
        _logger.LogInformation("PUT api/Categories/{id} {date}", id, DateTime.Now);
        var res = await service.UpdateCategoryAsync(id, request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> DeleteCategory(int id)
    {
        _logger.LogInformation("DELETE api/Categories/{id} {date}", id, DateTime.Now);
        var res = await service.DeleteCategoryAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }
}
