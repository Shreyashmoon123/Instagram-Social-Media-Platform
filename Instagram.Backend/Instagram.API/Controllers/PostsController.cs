using Instagram.Application.Features.Posts.DTOs;
using Instagram.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Instagram.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PostsController : ControllerBase
{
    private readonly IPostService _postService;

    public PostsController(IPostService postService)
    {
        _postService = postService;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePost(
        CreatePostRequestDto request)
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var post = await _postService.CreatePostAsync(
                userId.Value,
                request);

            return CreatedAtAction(
                nameof(GetPostById),
                new { id = post.Id },
                post);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPostById(Guid id)
    {
        var post = await _postService.GetPostByIdAsync(id);

        if (post == null)
            return NotFound("Post not found.");

        return Ok(post);
    }

    [HttpGet("my-posts")]
    public async Task<IActionResult> GetMyPosts()
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        var posts = await _postService.GetMyPostsAsync(userId.Value);

        return Ok(posts);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdatePost(
        Guid id,
        UpdatePostRequestDto request)
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var post = await _postService.UpdatePostAsync(
                userId.Value,
                id,
                request);

            return Ok(post);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeletePost(Guid id)
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            await _postService.DeletePostAsync(userId.Value, id);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    private Guid? GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (Guid.TryParse(userId, out var parsedUserId))
            return parsedUserId;

        return null;
    }
}