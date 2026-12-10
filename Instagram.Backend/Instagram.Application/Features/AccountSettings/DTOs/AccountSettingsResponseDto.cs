namespace Instagram.Application.Features.AccountSettings.DTOs;

public class AccountSettingsResponseDto
{
    public Guid UserId { get; set; }
    public bool IsPrivateAccount { get; set; }
    public bool AllowMessageRequests { get; set; }
    public bool AllowNotifications { get; set; }
    public bool IsActive { get; set; }
}