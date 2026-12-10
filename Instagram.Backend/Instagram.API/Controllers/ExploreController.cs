using System.Security.Claims;
using Instagram.Application.Features.Discovery.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Instagram.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExploreController : ControllerBase
{
    private readonly IDiscoveryService _discoveryService;

    public ExploreController(IDiscoveryService discoveryService)
    {
        _discoveryService = discoveryService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("posts")]
    public async Task<IActionResult> GetExplorePosts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _discoveryService.GetExplorePostsAsync(
            CurrentUserId, pageNumber, pageSize);

        return Ok(result);
    }

    [HttpGet("suggested-users")]
    public async Task<IActionResult> GetSuggestedUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _discoveryService.GetSuggestedUsersAsync(
            CurrentUserId, pageNumber, pageSize);

        return Ok(result);
    }

    [HttpGet("popular-posts")]
    public async Task<IActionResult> GetPopularPosts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _discoveryService.GetPopularPostsAsync(
            CurrentUserId, pageNumber, pageSize);

        return Ok(result);
    }
}