using Instagram.Application.Features.Stories.DTOs;
using Instagram.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Instagram.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class StoriesController : ControllerBase
{
    private readonly IStoryService _storyService;

    public StoriesController(IStoryService storyService)
    {
        _storyService = storyService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> CreateStory(
        CreateStoryRequestDto request)
    {
        var result = await _storyService.CreateStoryAsync(
            CurrentUserId,
            request);

        return Ok(result);
    }

    [HttpGet("feed")]
    public async Task<IActionResult> GetFeed()
    {
        var result = await _storyService.GetFeedAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetUserStories(Guid userId)
    {
        var result = await _storyService.GetUserStoriesAsync(
            CurrentUserId,
            userId);

        return Ok(result);
    }

    [HttpPost("{storyId:guid}/view")]
    public async Task<IActionResult> ViewStory(Guid storyId)
    {
        await _storyService.ViewStoryAsync(CurrentUserId, storyId);

        return Ok(new
        {
            Message = "Story viewed successfully."
        });
    }

    [HttpGet("{storyId:guid}/viewers")]
    public async Task<IActionResult> GetViewers(Guid storyId)
    {
        var result = await _storyService.GetViewersAsync(
            CurrentUserId,
            storyId);

        return Ok(result);
    }

    [HttpDelete("{storyId:guid}")]
    public async Task<IActionResult> DeleteStory(Guid storyId)
    {
        await _storyService.DeleteStoryAsync(CurrentUserId, storyId);

        return Ok(new
        {
            Message = "Story deleted successfully."
        });
    }
}