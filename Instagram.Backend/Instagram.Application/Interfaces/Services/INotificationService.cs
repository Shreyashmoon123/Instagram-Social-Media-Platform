using Instagram.Application.Features.Notifications.DTOs;
using Instagram.Domain.Enums;

namespace Instagram.Application.Interfaces.Services;

public interface INotificationService
{
    Task<List<NotificationResponseDto>> GetAllAsync(Guid userId);
    Task<List<NotificationResponseDto>> GetUnreadAsync(Guid userId);
    Task<UnreadCountResponseDto> GetUnreadCountAsync(Guid userId);
    Task MarkAsReadAsync(Guid userId, Guid notificationId);
    Task MarkAllAsReadAsync(Guid userId);
    Task DeleteAsync(Guid userId, Guid notificationId);

    Task CreateAsync(
        Guid recipientUserId,
        Guid? actorUserId,
        NotificationType type,
        Guid? postId = null,
        Guid? commentId = null);
}