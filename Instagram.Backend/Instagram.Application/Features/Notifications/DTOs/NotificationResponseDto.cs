using Instagram.Domain.Enums;

namespace Instagram.Application.Features.Notifications.DTOs;

public class NotificationResponseDto
{
    public Guid Id { get; set; }
    public Guid? ActorUserId { get; set; }
    public string ActorUserName { get; set; } = string.Empty;
    public string? ActorProfileImageUrl { get; set; }
    public NotificationType Type { get; set; }
    public Guid? PostId { get; set; }
    public Guid? CommentId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}