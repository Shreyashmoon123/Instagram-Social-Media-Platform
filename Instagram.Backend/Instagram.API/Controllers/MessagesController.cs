using System.Security.Claims;
using Instagram.Application.Features.Messaging.DTOs;
using Instagram.Application.Features.Messaging.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Instagram.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _messageService;

    public MessagesController(IMessageService messageService)
    {
        _messageService = messageService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("conversations/direct/{userId:guid}")]
    public async Task<IActionResult> CreateDirectConversation(Guid userId)
    {
        var result = await _messageService.CreateDirectConversationAsync(CurrentUserId, userId);
        return Ok(result);
    }

    [HttpPost("conversations/group")]
    public async Task<IActionResult> CreateGroup(CreateGroupRequestDto request)
    {
        var result = await _messageService.CreateGroupAsync(CurrentUserId, request);
        return Ok(result);
    }

    [HttpGet("conversations")]
    public async Task<IActionResult> GetConversations()
    {
        var result = await _messageService.GetConversationsAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpGet("conversations/{conversationId:guid}/messages")]
    public async Task<IActionResult> GetMessages(Guid conversationId)
    {
        var result = await _messageService.GetMessagesAsync(CurrentUserId, conversationId);
        return Ok(result);
    }

    [HttpPost("conversations/{conversationId:guid}/messages")]
    public async Task<IActionResult> SendMessage(
        Guid conversationId,
        SendMessageRequestDto request)
    {
        var result = await _messageService.SendMessageAsync(CurrentUserId, conversationId, request);
        return Ok(result);
    }

    [HttpPut("{messageId:guid}")]
    public async Task<IActionResult> UpdateMessage(
        Guid messageId,
        UpdateMessageRequestDto request)
    {
        var result = await _messageService.UpdateMessageAsync(CurrentUserId, messageId, request);
        return Ok(result);
    }

    [HttpDelete("{messageId:guid}")]
    public async Task<IActionResult> DeleteMessage(Guid messageId)
    {
        await _messageService.DeleteMessageAsync(CurrentUserId, messageId);
        return Ok(new { message = "Message deleted successfully." });
    }

    [HttpPut("conversations/{conversationId:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid conversationId)
    {
        await _messageService.MarkAsReadAsync(CurrentUserId, conversationId);
        return Ok(new { message = "Conversation marked as read." });
    }

    [HttpPost("conversations/{conversationId:guid}/members/{userId:guid}")]
    public async Task<IActionResult> AddGroupMember(Guid conversationId, Guid userId)
    {
        await _messageService.AddGroupMemberAsync(CurrentUserId, conversationId, userId);
        return Ok(new { message = "Member added successfully." });
    }

    [HttpDelete("conversations/{conversationId:guid}/members/{userId:guid}")]
    public async Task<IActionResult> RemoveGroupMember(Guid conversationId, Guid userId)
    {
        await _messageService.RemoveGroupMemberAsync(CurrentUserId, conversationId, userId);
        return Ok(new { message = "Member removed successfully." });
    }

    [HttpPut("conversations/{conversationId:guid}/name")]
    public async Task<IActionResult> UpdateGroupName(
        Guid conversationId,
        [FromBody] string groupName)
    {
        await _messageService.UpdateGroupNameAsync(CurrentUserId, conversationId, groupName);
        return Ok(new { message = "Group name updated successfully." });
    }
}