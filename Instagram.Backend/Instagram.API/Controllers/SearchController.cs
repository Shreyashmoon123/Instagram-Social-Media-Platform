using System.Security.Claims;
using Instagram.Application.Features.Discovery.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Instagram.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SearchController : ControllerBase
{
    private readonly IDiscoveryService _discoveryService;

    public SearchController(IDiscoveryService discoveryService)
    {
        _discoveryService = discoveryService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("users")]
    public async Task<IActionResult> SearchUsers(
        [FromQuery] string query,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _discoveryService.SearchUsersAsync(
            CurrentUserId, query, pageNumber, pageSize);

        return Ok(result);
    }

    [HttpGet("posts")]
    public async Task<IActionResult> SearchPosts(
        [FromQuery] string query,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _discoveryService.SearchPostsAsync(
            CurrentUserId, query, pageNumber, pageSize);

        return Ok(result);
    }
}