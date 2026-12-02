using Application.DTOs.ads;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdsController(
    IAdService adService,
    ILogger<AdsController> logger) : ControllerBase
{
    private IAdService service = adService;
    private ILogger<AdsController> _logger = logger;

    [HttpGet]
    public async Task<PagedResponse<AdDto>> GetAds([FromQuery] AdFilter filter)
    {
        _logger.LogInformation("GET api/Ads {date}", DateTime.Now);
        var res = await service.GetAdsAsync(filter);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<AdDto>> GetAd(int id)
    {
        _logger.LogInformation("GET api/Ads/{id} {date}", id, DateTime.Now);
        var res = await service.GetAdAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddAd(CreateAdDto request)
    {
        _logger.LogInformation("POST api/Ads {date}", DateTime.Now);
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }
        request.UserId = userId;
        var res = await service.AddAdAsync(request);
        Response.StatusCode = (int)res.StatusCode;
        return StatusCode((int)res.StatusCode, res);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> UpdateAd(int id, UpdateAdDto request)
    {
        _logger.LogInformation("PUT api/Ads/{id} {date}", id, DateTime.Now);
        if (!User.IsInRole("Admin") && !TryGetUserId(out _))
        {
            return Unauthorized();
        }
        var ownerUserId = User.IsInRole("Admin") ? null : GetUserId();
        var res = await service.UpdateAdAsync(id, request, ownerUserId);
        Response.StatusCode = (int)res.StatusCode;
        return StatusCode((int)res.StatusCode, res);
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> DeleteAd(int id)
    {
        _logger.LogInformation("DELETE api/Ads/{id} {date}", id, DateTime.Now);
        if (!User.IsInRole("Admin") && !TryGetUserId(out _))
        {
            return Unauthorized();
        }
        var ownerUserId = User.IsInRole("Admin") ? null : GetUserId();
        var res = await service.DeleteAdAsync(id, ownerUserId);
        Response.StatusCode = (int)res.StatusCode;
        return StatusCode((int)res.StatusCode, res);
    }

    [HttpGet("search")]
    public async Task<PagedResponse<AdDto>> SearchAds([FromQuery] AdFilter filter)
    {
        _logger.LogInformation("GET api/Ads/search?title={title} {date}", filter.Title, DateTime.Now);
        var res = await service.GetAdsAsync(filter);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("filter")]
    public async Task<PagedResponse<AdDto>> FilterAds([FromQuery] AdFilter filter)
    {
        _logger.LogInformation("GET api/Ads/filter?minPrice={minPrice}&maxPrice={maxPrice} {date}", filter.MinPrice, filter.MaxPrice, DateTime.Now);
        var res = await service.GetAdsAsync(filter);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("sort")]
    public async Task<PagedResponse<AdDto>> SortAds([FromQuery] AdFilter filter)
    {
        _logger.LogInformation("GET api/Ads/sort?order={order} {date}", filter.Order, DateTime.Now);
        var res = await service.GetAdsAsync(filter);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("category/{categoryId:int}")]
    public async Task<PagedResponse<AdDto>> GetCategoryAds(int categoryId, [FromQuery] AdFilter filter)
    {
        _logger.LogInformation("GET api/Ads/category/{categoryId} {date}", categoryId, DateTime.Now);
        var res = await service.GetCategoryAdsAsync(categoryId, filter);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("user/{userId:int}")]
    public async Task<PagedResponse<AdDto>> GetUserAds(int userId, [FromQuery] AdFilter filter)
    {
        _logger.LogInformation("GET api/Ads/user/{userId} {date}", userId, DateTime.Now);
        var res = await service.GetUserAdsAsync(userId, filter);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("{id:int}/views")]
    public async Task<ApiResponse<int>> GetAdViews(int id)
    {
        _logger.LogInformation("GET api/Ads/{id}/views {date}", id, DateTime.Now);
        var res = await service.GetAdViewsAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    private bool TryGetUserId(out int userId)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
    }

    private int? GetUserId()
    {
        return TryGetUserId(out var userId) ? userId : null;
    }
}
