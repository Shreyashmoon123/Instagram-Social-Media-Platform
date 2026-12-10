namespace Instagram.Domain.Entities;

public class StoryView
{
    public Guid StoryId { get; set; }

    public Guid ViewerUserId { get; set; }

    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;

    public Story Story { get; set; } = null!;

    public User Viewer { get; set; } = null!;
}