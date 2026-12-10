using Instagram.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Instagram.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FollowController : ControllerBase
{
    private readonly IFollowService _followService;

    public FollowController(IFollowService followService)
    {
        _followService = followService;
    }

    [HttpPost("{userId:guid}")]
    public async Task<IActionResult> Follow(Guid userId)
    {
        var currentUserId = GetUserId();

        if (currentUserId == null)
            return Unauthorized();

        try
        {
            var result = await _followService.FollowUserAsync(
                currentUserId.Value,
                userId);

            return Ok(new { message = result });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> Unfollow(Guid userId)
    {
        var currentUserId = GetUserId();

        if (currentUserId == null)
            return Unauthorized();

        await _followService.UnfollowUserAsync(currentUserId.Value, userId);

        return NoContent();
    }

    [HttpGet("followers")]
    public async Task<IActionResult> GetFollowers()
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        return Ok(await _followService.GetFollowersAsync(userId.Value));
    }

    [HttpGet("following")]
    public async Task<IActionResult> GetFollowing()
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        return Ok(await _followService.GetFollowingAsync(userId.Value));
    }

    [HttpGet("requests")]
    public async Task<IActionResult> GetRequests()
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        return Ok(await _followService.GetPendingRequestsAsync(userId.Value));
    }

    [HttpPut("requests/{requestId:guid}/accept")]
    public async Task<IActionResult> AcceptRequest(Guid requestId)
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            await _followService.AcceptRequestAsync(userId.Value, requestId);
            return Ok(new { message = "Follow request accepted." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut("requests/{requestId:guid}/reject")]
    public async Task<IActionResult> RejectRequest(Guid requestId)
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            await _followService.RejectRequestAsync(userId.Value, requestId);
            return Ok(new { message = "Follow request rejected." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    private Guid? GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userId, out var parsedUserId)
            ? parsedUserId
            : null;
    }
}