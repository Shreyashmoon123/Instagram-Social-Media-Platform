using System.Security.Claims;
using Instagram.Application.Features.Feed.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Instagram.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HomeFeedController : ControllerBase
{
    private readonly IHomeFeedService _homeFeedService;

    public HomeFeedController(IHomeFeedService homeFeedService)
    {
        _homeFeedService = homeFeedService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetFeed(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _homeFeedService.GetFeedAsync(
            CurrentUserId,
            pageNumber,
            pageSize);

        return Ok(result);
    }
}