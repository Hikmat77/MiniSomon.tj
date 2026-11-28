using Application.DTOs.ads;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavoritesController(
    IFavoriteService favoriteService,
    ILogger<FavoritesController> logger) : ControllerBase
{
    private IFavoriteService service = favoriteService;
    private ILogger<FavoritesController> _logger = logger;

    [HttpPost("{adId:int}")]
    public async Task<ApiResponse<string>> AddFavorite(int adId, [FromQuery] int userId)
    {
        _logger.LogInformation("POST api/Favorites/{adId}?userId={userId} {date}", adId, userId, DateTime.Now);
        var res = await service.AddFavoriteAsync(adId, userId);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpDelete("{adId:int}")]
    public async Task<ApiResponse<string>> DeleteFavorite(int adId, [FromQuery] int userId)
    {
        _logger.LogInformation("DELETE api/Favorites/{adId}?userId={userId} {date}", adId, userId, DateTime.Now);
        var res = await service.DeleteFavoriteAsync(adId, userId);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("user/{userId:int}")]
    public async Task<ApiResponse<List<AdDto>>> GetUserFavorites(int userId)
    {
        _logger.LogInformation("GET api/Favorites/user/{userId} {date}", userId, DateTime.Now);
        var res = await service.GetUserFavoritesAsync(userId);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpGet("count/{adId:int}")]
    public async Task<ApiResponse<int>> GetFavoritesCount(int adId)
    {
        _logger.LogInformation("GET api/Favorites/count/{adId} {date}", adId, DateTime.Now);
        var res = await service.GetFavoritesCountAsync(adId);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }
}
