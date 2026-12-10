using Instagram.Application.Features.Messaging.DTOs;

namespace Instagram.Application.Features.Messaging.Services;

public interface IMessageService
{
    Task<ConversationResponseDto> CreateDirectConversationAsync(Guid currentUserId, Guid userId);
    Task<ConversationResponseDto> CreateGroupAsync(Guid currentUserId, CreateGroupRequestDto request);
    Task<List<ConversationResponseDto>> GetConversationsAsync(Guid currentUserId);
    Task<List<MessageResponseDto>> GetMessagesAsync(Guid currentUserId, Guid conversationId);
    Task<MessageResponseDto> SendMessageAsync(Guid currentUserId, Guid conversationId, SendMessageRequestDto request);
    Task<MessageResponseDto> UpdateMessageAsync(Guid currentUserId, Guid messageId, UpdateMessageRequestDto request);
    Task DeleteMessageAsync(Guid currentUserId, Guid messageId);
    Task MarkAsReadAsync(Guid currentUserId, Guid conversationId);
    Task AddGroupMemberAsync(Guid currentUserId, Guid conversationId, Guid userId);
    Task RemoveGroupMemberAsync(Guid currentUserId, Guid conversationId, Guid userId);
    Task UpdateGroupNameAsync(Guid currentUserId, Guid conversationId, string groupName);
}