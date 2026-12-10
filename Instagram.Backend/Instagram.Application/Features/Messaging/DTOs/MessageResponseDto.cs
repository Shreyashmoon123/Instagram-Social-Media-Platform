namespace Instagram.Application.Features.Messaging.DTOs;

public class MessageResponseDto
{
    public Guid Id { get; set; }
    public Guid SenderUserId { get; set; }
    public string SenderUserName { get; set; } = string.Empty;
    public string? SenderProfileImageUrl { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? EditedAt { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsMine { get; set; }
}