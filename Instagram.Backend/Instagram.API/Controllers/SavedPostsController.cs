using Instagram.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Instagram.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SavedPostsController : ControllerBase
{
    private readonly ISavedPostService _savedPostService;

    public SavedPostsController(ISavedPostService savedPostService)
    {
        _savedPostService = savedPostService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("{postId:guid}")]
    public async Task<IActionResult> SavePost(Guid postId)
    {
        var result = await _savedPostService.SavePostAsync(CurrentUserId, postId);
        return Ok(result);
    }

    [HttpDelete("{postId:guid}")]
    public async Task<IActionResult> UnsavePost(Guid postId)
    {
        await _savedPostService.UnsavePostAsync(CurrentUserId, postId);
        return Ok(new { Message = "Post unsaved successfully." });
    }

    [HttpGet]
    public async Task<IActionResult> GetSavedPosts()
    {
        var result = await _savedPostService.GetSavedPostsAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpGet("check/{postId:guid}")]
    public async Task<IActionResult> IsPostSaved(Guid postId)
    {
        var result = await _savedPostService.IsPostSavedAsync(CurrentUserId, postId);
        return Ok(new { PostId = postId, IsSaved = result });
    }
}