using Instagram.Application.Features.Messaging.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;

namespace Instagram.Application.Features.Messaging.Services;

public class MessageService : IMessageService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IUserRepository _userRepository;

    public MessageService(
        IConversationRepository conversationRepository,
        IUserRepository userRepository)
    {
        _conversationRepository = conversationRepository;
        _userRepository = userRepository;
    }

    public async Task<ConversationResponseDto> CreateDirectConversationAsync(
        Guid currentUserId,
        Guid userId)
    {
        if (currentUserId == userId)
            throw new InvalidOperationException("You cannot create a conversation with yourself.");

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null || !user.IsActive)
            throw new KeyNotFoundException("User not found.");

        var existing = await _conversationRepository.GetDirectConversationAsync(
            currentUserId,
            userId);

        if (existing != null)
            return MapConversation(existing, currentUserId);

        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            IsGroup = false,
            CreatedAt = DateTime.UtcNow,
            Members = new List<ConversationMember>
            {
                new()
                {
                    UserId = currentUserId,
                    JoinedAt = DateTime.UtcNow,
                    LastReadAt = DateTime.UtcNow
                },
                new()
                {
                    UserId = userId,
                    JoinedAt = DateTime.UtcNow,
                    LastReadAt = DateTime.UtcNow
                }
            }
        };

        await _conversationRepository.AddConversationAsync(conversation);

        var created = await _conversationRepository.GetByIdAsync(conversation.Id);

        return MapConversation(created!, currentUserId);
    }

    public async Task<ConversationResponseDto> CreateGroupAsync(
        Guid currentUserId,
        CreateGroupRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.GroupName))
            throw new ArgumentException("Group name is required.");

        var memberIds = request.MemberUserIds
            .Where(id => id != currentUserId)
            .Distinct()
            .ToList();

        if (memberIds.Count < 2)
            throw new ArgumentException("A group must contain at least two other users.");

        foreach (var memberId in memberIds)
        {
            var user = await _userRepository.GetByIdAsync(memberId);

            if (user == null || !user.IsActive)
                throw new KeyNotFoundException($"User {memberId} not found or inactive.");
        }

        var now = DateTime.UtcNow;

        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            IsGroup = true,
            GroupName = request.GroupName.Trim(),
            CreatedAt = now,
            Members = new List<ConversationMember>
            {
                new()
                {
                    UserId = currentUserId,
                    JoinedAt = now,
                    LastReadAt = now
                }
            }
        };

        foreach (var memberId in memberIds)
        {
            conversation.Members.Add(new ConversationMember
            {
                UserId = memberId,
                JoinedAt = now,
                LastReadAt = now
            });
        }

        await _conversationRepository.AddConversationAsync(conversation);

        var created = await _conversationRepository.GetByIdAsync(conversation.Id);

        return MapConversation(created!, currentUserId);
    }

    public async Task<List<ConversationResponseDto>> GetConversationsAsync(Guid currentUserId)
    {
        var conversations = await _conversationRepository.GetForUserAsync(currentUserId);

        return conversations
            .OrderByDescending(c => c.Messages
                .Select(m => (DateTime?)m.CreatedAt)
                .Max() ?? c.CreatedAt)
            .Select(c => MapConversation(c, currentUserId))
            .ToList();
    }

    public async Task<List<MessageResponseDto>> GetMessagesAsync(
        Guid currentUserId,
        Guid conversationId)
    {
        await EnsureMemberAsync(currentUserId, conversationId);

        var messages = await _conversationRepository.GetMessagesAsync(conversationId);

        return messages.Select(m => MapMessage(m, currentUserId)).ToList();
    }

    public async Task<MessageResponseDto> SendMessageAsync(
        Guid currentUserId,
        Guid conversationId,
        SendMessageRequestDto request)
    {
        await EnsureMemberAsync(currentUserId, conversationId);

        if (string.IsNullOrWhiteSpace(request.Content))
            throw new ArgumentException("Message content is required.");

        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversationId,
            SenderUserId = currentUserId,
            Content = request.Content.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        await _conversationRepository.AddMessageAsync(message);

        var saved = await _conversationRepository.GetMessageByIdAsync(message.Id);

        return MapMessage(saved!, currentUserId);
    }

    public async Task<MessageResponseDto> UpdateMessageAsync(
        Guid currentUserId,
        Guid messageId,
        UpdateMessageRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            throw new ArgumentException("Message content is required.");

        var message = await _conversationRepository.GetMessageByIdAsync(messageId);

        if (message == null || message.IsDeleted)
            throw new KeyNotFoundException("Message not found.");

        if (message.SenderUserId != currentUserId)
            throw new UnauthorizedAccessException("You can only edit your own messages.");

        if (!await _conversationRepository.IsMemberAsync(message.ConversationId, currentUserId))
            throw new UnauthorizedAccessException("You are not a member of this conversation.");

        message.Content = request.Content.Trim();
        message.EditedAt = DateTime.UtcNow;

        await _conversationRepository.SaveChangesAsync();

        return MapMessage(message, currentUserId);
    }

    public async Task DeleteMessageAsync(Guid currentUserId, Guid messageId)
    {
        var message = await _conversationRepository.GetMessageByIdAsync(messageId);

        if (message == null || message.IsDeleted)
            throw new KeyNotFoundException("Message not found.");

        if (message.SenderUserId != currentUserId)
            throw new UnauthorizedAccessException("You can only delete your own messages.");

        message.IsDeleted = true;
        message.Content = string.Empty;
        message.EditedAt = DateTime.UtcNow;

        await _conversationRepository.SaveChangesAsync();
    }

    public async Task MarkAsReadAsync(Guid currentUserId, Guid conversationId)
    {
        await EnsureMemberAsync(currentUserId, conversationId);

        var conversation = await _conversationRepository.GetByIdAsync(conversationId);

        var member = conversation!.Members.First(m => m.UserId == currentUserId);
        member.LastReadAt = DateTime.UtcNow;

        await _conversationRepository.SaveChangesAsync();
    }

    public async Task AddGroupMemberAsync(
        Guid currentUserId,
        Guid conversationId,
        Guid userId)
    {
        var conversation = await GetGroupForMemberAsync(currentUserId, conversationId);

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null || !user.IsActive)
            throw new KeyNotFoundException("User not found.");

        if (conversation.Members.Any(m => m.UserId == userId))
            throw new InvalidOperationException("User is already a member.");

        conversation.Members.Add(new ConversationMember
        {
            ConversationId = conversationId,
            UserId = userId,
            JoinedAt = DateTime.UtcNow,
            LastReadAt = DateTime.UtcNow
        });

        await _conversationRepository.SaveChangesAsync();
    }

    public async Task RemoveGroupMemberAsync(
        Guid currentUserId,
        Guid conversationId,
        Guid userId)
    {
        var conversation = await GetGroupForMemberAsync(currentUserId, conversationId);

        var member = conversation.Members.FirstOrDefault(m => m.UserId == userId);

        if (member == null)
            throw new KeyNotFoundException("Group member not found.");

        conversation.Members.Remove(member);

        await _conversationRepository.SaveChangesAsync();
    }

    public async Task UpdateGroupNameAsync(
        Guid currentUserId,
        Guid conversationId,
        string groupName)
    {
        if (string.IsNullOrWhiteSpace(groupName))
            throw new ArgumentException("Group name is required.");

        var conversation = await GetGroupForMemberAsync(currentUserId, conversationId);

        conversation.GroupName = groupName.Trim();

        await _conversationRepository.SaveChangesAsync();
    }

    private async Task EnsureMemberAsync(Guid userId, Guid conversationId)
    {
        if (!await _conversationRepository.IsMemberAsync(conversationId, userId))
            throw new UnauthorizedAccessException("You are not a member of this conversation.");
    }

    private async Task<Conversation> GetGroupForMemberAsync(
        Guid userId,
        Guid conversationId)
    {
        var conversation = await _conversationRepository.GetByIdAsync(conversationId);

        if (conversation == null)
            throw new KeyNotFoundException("Conversation not found.");

        if (!conversation.IsGroup)
            throw new InvalidOperationException("This operation is only available for group conversations.");

        if (!conversation.Members.Any(m => m.UserId == userId))
            throw new UnauthorizedAccessException("You are not a member of this group.");

        return conversation;
    }

    private static ConversationResponseDto MapConversation(
        Conversation conversation,
        Guid currentUserId)
    {
        var latestMessage = conversation.Messages
            .OrderByDescending(m => m.CreatedAt)
            .FirstOrDefault();

        var currentMember = conversation.Members
            .FirstOrDefault(m => m.UserId == currentUserId);

        var unreadCount = currentMember == null
            ? 0
            : conversation.Messages.Count(m =>
                m.SenderUserId != currentUserId &&
                m.CreatedAt > currentMember.LastReadAt);

        return new ConversationResponseDto
        {
            Id = conversation.Id,
            IsGroup = conversation.IsGroup,
            GroupName = conversation.GroupName,
            CreatedAt = conversation.CreatedAt,
            LastMessage = latestMessage == null
                ? null
                : latestMessage.IsDeleted ? "Message deleted" : latestMessage.Content,
            LastMessageAt = latestMessage?.CreatedAt,
            UnreadCount = unreadCount,
            Members = conversation.Members.Select(m => new ConversationMemberResponseDto
            {
                UserId = m.UserId,
                UserName = m.User.UserName,
                FullName = m.User.Profile?.FullName,
                ProfileImageUrl = m.User.Profile?.ProfileImageUrl,
                JoinedAt = m.JoinedAt
            }).ToList()
        };
    }

    private static MessageResponseDto MapMessage(Message message, Guid currentUserId)
    {
        return new MessageResponseDto
        {
            Id = message.Id,
            SenderUserId = message.SenderUserId,
            SenderUserName = message.Sender.UserName,
            SenderProfileImageUrl = message.Sender.Profile?.ProfileImageUrl,
            Content = message.IsDeleted ? string.Empty : message.Content,
            CreatedAt = message.CreatedAt,
            EditedAt = message.EditedAt,
            IsDeleted = message.IsDeleted,
            IsMine = message.SenderUserId == currentUserId
        };
    }
}