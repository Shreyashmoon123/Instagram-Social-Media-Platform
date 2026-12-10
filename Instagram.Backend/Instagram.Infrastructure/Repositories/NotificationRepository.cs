using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly InstagramDbContext _context;

    public NotificationRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Notification notification)
    {
        await _context.Notifications.AddAsync(notification);
        await _context.SaveChangesAsync();
    }

    public Task<List<Notification>> GetAllAsync(Guid userId)
    {
        return _context.Notifications
            .Include(n => n.Actor)
                .ThenInclude(u => u!.Profile)
            .Where(n => n.RecipientUserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public Task<List<Notification>> GetUnreadAsync(Guid userId)
    {
        return _context.Notifications
            .Include(n => n.Actor)
                .ThenInclude(u => u!.Profile)
            .Where(n =>
                n.RecipientUserId == userId &&
                !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public Task<Notification?> GetByIdAsync(Guid notificationId)
    {
        return _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId);
    }

    public Task<int> GetUnreadCountAsync(Guid userId)
    {
        return _context.Notifications.CountAsync(n =>
            n.RecipientUserId == userId &&
            !n.IsRead);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Notification notification)
    {
        _context.Notifications.Remove(notification);
        await _context.SaveChangesAsync();
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        var notifications = await _context.Notifications
            .Where(n =>
                n.RecipientUserId == userId &&
                !n.IsRead)
            .ToListAsync();

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
        }

        await _context.SaveChangesAsync();
    }
}