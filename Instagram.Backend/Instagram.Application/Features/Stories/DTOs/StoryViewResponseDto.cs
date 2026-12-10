namespace Instagram.Application.Features.Stories.DTOs;

public class StoryViewResponseDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public DateTime ViewedAt { get; set; }
}