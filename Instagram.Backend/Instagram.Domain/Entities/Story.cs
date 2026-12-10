namespace Instagram.Domain.Entities;

public class Story
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string MediaUrl { get; set; } = string.Empty;

    public string MediaType { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime ExpiresAt { get; set; }

    public User User { get; set; } = null!;

    public ICollection<StoryView> Views { get; set; } = new List<StoryView>();
}