namespace Instagram.Application.Features.Users.DTOs;

public class ProfileResponseDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? Website { get; set; }
    public DateTime CreatedAt { get; set; }
}