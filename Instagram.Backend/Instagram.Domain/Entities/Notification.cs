using Instagram.Domain.Enums;

namespace Instagram.Domain.Entities;

public class Notification
{
    public Guid Id { get; set; }

    public Guid RecipientUserId { get; set; }

    public Guid? ActorUserId { get; set; }

    public NotificationType Type { get; set; }

    public Guid? PostId { get; set; }

    public Guid? CommentId { get; set; }

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User Recipient { get; set; } = null!;

    public User? Actor { get; set; }

    public Post? Post { get; set; }

    public Comment? Comment { get; set; }
}