namespace Instagram.Application.Features.Discovery.DTOs;

public class DiscoveryUserResponseDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? Bio { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsFollowing { get; set; }
}