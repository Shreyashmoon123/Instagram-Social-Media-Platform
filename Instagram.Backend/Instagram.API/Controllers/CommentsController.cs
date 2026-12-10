using Instagram.Application.Features.Comments.DTOs;
using Instagram.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Instagram.API.Controllers;

[ApiController]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpPost("api/Posts/{postId:guid}/comments")]
    public async Task<IActionResult> AddComment(
        Guid postId,
        CreateCommentRequestDto request)
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var comment = await _commentService.AddCommentAsync(
                userId.Value,
                postId,
                request);

            return Ok(comment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("api/Posts/{postId:guid}/comments")]
    public async Task<IActionResult> GetComments(Guid postId)
    {
        try
        {
            var comments = await _commentService.GetCommentsAsync(postId);
            return Ok(comments);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("api/Comments/{id:guid}")]
    public async Task<IActionResult> DeleteComment(Guid id)
    {
        var userId = GetUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            await _commentService.DeleteCommentAsync(userId.Value, id);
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

        return Guid.TryParse(userId, out var parsedUserId)
            ? parsedUserId
            : null;
    }
}