using Instagram.Application.Features.AccountSettings.DTOs;
using Instagram.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Instagram.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AccountSettingsController : ControllerBase
{
    private readonly IAccountSettingsService _service;

    public AccountSettingsController(IAccountSettingsService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetSettings()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var result = await _service.GetSettingsAsync(userId.Value);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("privacy")]
    public async Task<IActionResult> UpdatePrivacy(
        UpdatePrivacySettingsRequestDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var result = await _service.UpdatePrivacyAsync(userId.Value, request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("message-requests")]
    public async Task<IActionResult> UpdateMessageRequests(
        UpdateMessageRequestSettingsDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var result = await _service.UpdateMessageRequestsAsync(userId.Value, request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("notifications")]
    public async Task<IActionResult> UpdateNotifications(
        UpdateNotificationSettingsDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var result = await _service.UpdateNotificationsAsync(userId.Value, request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("deactivate")]
    public async Task<IActionResult> DeactivateAccount()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var result = await _service.DeactivateAccountAsync(userId.Value);
            return Ok(new
            {
                message = "Account deactivated successfully.",
                settings = result
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    private Guid? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (Guid.TryParse(userId, out var parsedUserId))
            return parsedUserId;

        return null;
    }
}