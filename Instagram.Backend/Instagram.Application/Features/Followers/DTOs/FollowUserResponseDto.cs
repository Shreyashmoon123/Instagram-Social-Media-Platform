namespace Instagram.Application.Features.Followers.DTOs;

public class FollowUserResponseDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public bool IsFollowing { get; set; }
}