namespace Instagram.Domain.Entities;

public class FollowRequest
{
    public Guid Id { get; set; }

    public Guid RequesterUserId { get; set; }

    public Guid TargetUserId { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? RespondedAt { get; set; }

    public User Requester { get; set; } = null!;

    public User Target { get; set; } = null!;
}