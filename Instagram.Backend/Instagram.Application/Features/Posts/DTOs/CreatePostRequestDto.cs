namespace Instagram.Application.Features.Posts.DTOs;

public class CreatePostRequestDto
{
    public string? Caption { get; set; }
    public List<CreatePostMediaDto> Media { get; set; } = [];
}

public class CreatePostMediaDto
{
    public string MediaUrl { get; set; } = string.Empty;
    public string MediaType { get; set; } = string.Empty;
}