namespace Instagram.Domain.Entities;

public class UserSettings
{
    public Guid UserId { get; set; }

    public bool IsPrivateAccount { get; set; } = false;

    public bool AllowMessageRequests { get; set; } = true;

    public bool AllowNotifications { get; set; } = true;
    public User User { get; set; } = null!;
}