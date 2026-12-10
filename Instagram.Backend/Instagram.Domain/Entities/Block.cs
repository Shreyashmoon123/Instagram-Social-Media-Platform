namespace Instagram.Domain.Entities;

public class Block
{
    public Guid BlockerUserId { get; set; }

    public Guid BlockedUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User Blocker { get; set; } = null!;

    public User Blocked { get; set; } = null!;
}