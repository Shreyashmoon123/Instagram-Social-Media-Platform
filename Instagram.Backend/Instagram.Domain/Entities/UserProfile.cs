namespace Instagram.Domain.Entities;

public class UserProfile
{
    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? Bio { get; set; }

    public string? ProfileImageUrl { get; set; }

    public string? Website { get; set; }
    public User User { get; set; } = null!;
}