namespace Instagram.Application.Features.Users.DTOs;

public class BlockStatusResponseDto
{
    public Guid UserId { get; set; }
    public bool IsBlockedByMe { get; set; }
    public bool IsBlockedByUser { get; set; }
}