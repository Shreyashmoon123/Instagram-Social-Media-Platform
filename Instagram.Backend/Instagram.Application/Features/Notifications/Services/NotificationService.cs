using Instagram.Application.Features.Notifications.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;
using Instagram.Domain.Enums;

namespace Instagram.Application.Features.Notifications.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationService(
        INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<List<NotificationResponseDto>> GetAllAsync(Guid userId)
    {
        var notifications = await _notificationRepository.GetAllAsync(userId);

        return notifications.Select(MapNotification).ToList();
    }

    public async Task<List<NotificationResponseDto>> GetUnreadAsync(Guid userId)
    {
        var notifications = await _notificationRepository.GetUnreadAsync(userId);

        return notifications.Select(MapNotification).ToList();
    }

    public async Task<UnreadCountResponseDto> GetUnreadCountAsync(Guid userId)
    {
        var count = await _notificationRepository.GetUnreadCountAsync(userId);

        return new UnreadCountResponseDto
        {
            UnreadCount = count
        };
    }

    public async Task MarkAsReadAsync(Guid userId, Guid notificationId)
    {
        var notification = await _notificationRepository.GetByIdAsync(notificationId);

        if (notification == null || notification.RecipientUserId != userId)
            throw new InvalidOperationException("Notification not found.");

        notification.IsRead = true;

        await _notificationRepository.SaveChangesAsync();
    }

    public Task MarkAllAsReadAsync(Guid userId)
    {
        return _notificationRepository.MarkAllAsReadAsync(userId);
    }

    public async Task DeleteAsync(Guid userId, Guid notificationId)
    {
        var notification = await _notificationRepository.GetByIdAsync(notificationId);

        if (notification == null || notification.RecipientUserId != userId)
            throw new InvalidOperationException("Notification not found.");

        await _notificationRepository.DeleteAsync(notification);
    }

    public async Task CreateAsync(
        Guid recipientUserId,
        Guid? actorUserId,
        NotificationType type,
        Guid? postId = null,
        Guid? commentId = null)
    {
        if (actorUserId == recipientUserId)
            return;

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            RecipientUserId = recipientUserId,
            ActorUserId = actorUserId,
            Type = type,
            PostId = postId,
            CommentId = commentId,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _notificationRepository.AddAsync(notification);
    }

    private static NotificationResponseDto MapNotification(
        Notification notification)
    {
        return new NotificationResponseDto
        {
            Id = notification.Id,
            ActorUserId = notification.ActorUserId,
            ActorUserName = notification.Actor?.UserName ?? string.Empty,
            ActorProfileImageUrl = notification.Actor?.Profile?.ProfileImageUrl,
            Type = notification.Type,
            PostId = notification.PostId,
            CommentId = notification.CommentId,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt
        };
    }
}