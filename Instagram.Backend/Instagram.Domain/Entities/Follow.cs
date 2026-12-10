namespace Instagram.Domain.Entities;

public class Follow
{
    public Guid FollowerUserId { get; set; }

    public Guid FollowedUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User Follower { get; set; } = null!;

    public User Followed { get; set; } = null!;
}