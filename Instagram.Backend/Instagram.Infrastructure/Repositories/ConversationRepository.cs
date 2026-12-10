using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class ConversationRepository : IConversationRepository
{
    private readonly InstagramDbContext _context;

    public ConversationRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public async Task<Conversation?> GetByIdAsync(Guid conversationId)
    {
        return await _context.Conversations
            .Include(c => c.Members)
                .ThenInclude(m => m.User)
                    .ThenInclude(u => u.Profile)
            .Include(c => c.Messages)
                .ThenInclude(m => m.Sender)
                    .ThenInclude(u => u.Profile)
            .FirstOrDefaultAsync(c => c.Id == conversationId);
    }

    public async Task<Conversation?> GetDirectConversationAsync(Guid firstUserId, Guid secondUserId)
    {
        return await _context.Conversations
            .Include(c => c.Members)
                .ThenInclude(m => m.User)
                    .ThenInclude(u => u.Profile)
            .Include(c => c.Messages)
            .Where(c => !c.IsGroup && c.Members.Count == 2)
            .FirstOrDefaultAsync(c =>
                c.Members.Any(m => m.UserId == firstUserId) &&
                c.Members.Any(m => m.UserId == secondUserId));
    }

    public async Task<List<Conversation>> GetForUserAsync(Guid userId)
    {
        return await _context.Conversations
            .Include(c => c.Members)
                .ThenInclude(m => m.User)
                    .ThenInclude(u => u.Profile)
            .Include(c => c.Messages)
            .Where(c => c.Members.Any(m => m.UserId == userId))
            .ToListAsync();
    }

    public async Task<List<Message>> GetMessagesAsync(Guid conversationId)
    {
        return await _context.Messages
            .Include(m => m.Sender)
                .ThenInclude(u => u.Profile)
            .Where(m => m.ConversationId == conversationId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<Message?> GetMessageByIdAsync(Guid messageId)
    {
        return await _context.Messages
            .Include(m => m.Sender)
                .ThenInclude(u => u.Profile)
            .FirstOrDefaultAsync(m => m.Id == messageId);
    }

    public async Task<bool> IsMemberAsync(Guid conversationId, Guid userId)
    {
        return await _context.ConversationMembers.AnyAsync(m =>
            m.ConversationId == conversationId &&
            m.UserId == userId);
    }

    public async Task AddConversationAsync(Conversation conversation)
    {
        await _context.Conversations.AddAsync(conversation);
        await _context.SaveChangesAsync();
    }

    public async Task AddMessageAsync(Message message)
    {
        await _context.Messages.AddAsync(message);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}