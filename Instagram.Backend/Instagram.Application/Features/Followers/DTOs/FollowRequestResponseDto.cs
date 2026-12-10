namespace Instagram.Application.Features.Followers.DTOs;

public class FollowRequestResponseDto
{
    public Guid Id { get; set; }
    public Guid RequesterUserId { get; set; }
    public string RequesterUserName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}