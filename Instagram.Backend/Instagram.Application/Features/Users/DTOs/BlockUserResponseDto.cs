namespace Instagram.Application.Features.Users.DTOs;

public class BlockUserResponseDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public DateTime BlockedAt { get; set; }
}