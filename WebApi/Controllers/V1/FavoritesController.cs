using Asp.Versioning;
using Application.DTOs.ads;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebAPI.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/favorites")]
public class FavoritesController(
    IFavoriteService favoriteService,
    ILogger<FavoritesController> logger) : ControllerBase
{
    private IFavoriteService service = favoriteService;
    private ILogger<FavoritesController> _logger = logger;

    [HttpPost("{adId:int}")]
    public async Task<IActionResult> AddFavorite(int adId, [FromQuery] int? userId)
    {
        if (!TryGetTargetUserId(userId, out var targetUserId))
        {
            return Forbid();
        }
        _logger.LogInformation("POST favorites/{adId}?userId={userId} {date}", adId, userId, DateTime.Now);
        var res = await service.AddFavoriteAsync(adId, targetUserId);
        Response.StatusCode = (int)res.StatusCode;
        return StatusCode((int)res.StatusCode, res);
    }

    [HttpDelete("{adId:int}")]
    public async Task<IActionResult> DeleteFavorite(int adId, [FromQuery] int? userId)
    {
        if (!TryGetTargetUserId(userId, out var targetUserId))
        {
            return Forbid();
        }
        _logger.LogInformation("DELETE favorites/{adId}?userId={userId} {date}", adId, userId, DateTime.Now);
        var res = await service.DeleteFavoriteAsync(adId, targetUserId);
        Response.StatusCode = (int)res.StatusCode;
        return StatusCode((int)res.StatusCode, res);
    }

    [HttpGet("user/{userId:int}")]
    public async Task<IActionResult> GetUserFavorites(int userId, [FromQuery] PaginationParameters pagination)
    {
        if (!TryGetTargetUserId(userId, out var targetUserId))
        {
            return Forbid();
        }
        _logger.LogInformation("GET favorites/user/{userId} {date}", userId, DateTime.Now);
        var res = await service.GetUserFavoritesAsync(targetUserId, pagination);
        Response.StatusCode = (int)res.StatusCode;
        return StatusCode((int)res.StatusCode, res);
    }

    [HttpGet("count/{adId:int}")]
    public async Task<ApiResponse<int>> GetFavoritesCount(int adId)
    {
        _logger.LogInformation("GET favorites/count/{adId} {date}", adId, DateTime.Now);
        var res = await service.GetFavoritesCountAsync(adId);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    private bool TryGetTargetUserId(int? requestedUserId, out int targetUserId)
    {
        var hasUserId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
        targetUserId = requestedUserId ?? currentUserId;

        return hasUserId
            && (User.IsInRole("Admin") || targetUserId == currentUserId);
    }
}
