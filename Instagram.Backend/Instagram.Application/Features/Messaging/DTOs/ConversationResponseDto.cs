namespace Instagram.Application.Features.Messaging.DTOs;

public class ConversationResponseDto
{
    public Guid Id { get; set; }
    public bool IsGroup { get; set; }
    public string? GroupName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? LastMessage { get; set; }
    public DateTime? LastMessageAt { get; set; }
    public int UnreadCount { get; set; }
    public List<ConversationMemberResponseDto> Members { get; set; } = new();
}