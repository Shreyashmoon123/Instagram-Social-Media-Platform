namespace Instagram.Application.Features.Stories.DTOs;

public class CreateStoryRequestDto
{
    public string MediaUrl { get; set; } = string.Empty;
    public string MediaType { get; set; } = string.Empty;
}