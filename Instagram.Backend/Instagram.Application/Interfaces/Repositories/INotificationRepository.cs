using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface INotificationRepository
{
    Task AddAsync(Notification notification);
    Task<List<Notification>> GetAllAsync(Guid userId);
    Task<List<Notification>> GetUnreadAsync(Guid userId);
    Task<Notification?> GetByIdAsync(Guid notificationId);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task SaveChangesAsync();
    Task DeleteAsync(Notification notification);
    Task MarkAllAsReadAsync(Guid userId);
}