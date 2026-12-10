using Instagram.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Instagram.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BlockController : ControllerBase
{
    private readonly IBlockService _blockService;

    public BlockController(IBlockService blockService)
    {
        _blockService = blockService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("{userId:guid}")]
    public async Task<IActionResult> BlockUser(Guid userId)
    {
        var result = await _blockService.BlockUserAsync(CurrentUserId, userId);
        return Ok(result);
    }

    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> UnblockUser(Guid userId)
    {
        await _blockService.UnblockUserAsync(CurrentUserId, userId);
        return Ok(new { Message = "User unblocked successfully." });
    }

    [HttpGet]
    public async Task<IActionResult> GetBlockedUsers()
    {
        var result = await _blockService.GetBlockedUsersAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpGet("check/{userId:guid}")]
    public async Task<IActionResult> GetBlockStatus(Guid userId)
    {
        var result = await _blockService.GetBlockStatusAsync(CurrentUserId, userId);
        return Ok(result);
    }
}