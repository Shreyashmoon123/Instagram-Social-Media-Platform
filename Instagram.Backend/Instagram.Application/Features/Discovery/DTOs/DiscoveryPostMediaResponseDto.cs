namespace Instagram.Application.Features.Discovery.DTOs;

public class DiscoveryPostMediaResponseDto
{
    public Guid Id { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public string MediaType { get; set; } = string.Empty;
    public int Position { get; set; }
}