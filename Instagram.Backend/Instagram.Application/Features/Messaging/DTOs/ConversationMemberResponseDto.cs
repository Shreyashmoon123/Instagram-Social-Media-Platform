namespace Instagram.Application.Features.Messaging.DTOs;

public class ConversationMemberResponseDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? ProfileImageUrl { get; set; }
    public DateTime JoinedAt { get; set; }
}