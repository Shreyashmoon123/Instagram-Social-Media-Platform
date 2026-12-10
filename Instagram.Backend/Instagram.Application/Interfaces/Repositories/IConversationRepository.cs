using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IConversationRepository
{
    Task<Conversation?> GetByIdAsync(Guid conversationId);
    Task<Conversation?> GetDirectConversationAsync(Guid firstUserId, Guid secondUserId);
    Task<List<Conversation>> GetForUserAsync(Guid userId);
    Task<List<Message>> GetMessagesAsync(Guid conversationId);
    Task<Message?> GetMessageByIdAsync(Guid messageId);
    Task<bool> IsMemberAsync(Guid conversationId, Guid userId);
    Task AddConversationAsync(Conversation conversation);
    Task AddMessageAsync(Message message);
    Task SaveChangesAsync();
}