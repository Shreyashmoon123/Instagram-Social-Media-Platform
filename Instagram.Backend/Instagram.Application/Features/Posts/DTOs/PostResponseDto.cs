namespace Instagram.Application.Features.Posts.DTOs;

public class PostResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<PostMediaResponseDto> Media { get; set; } = [];
}

public class PostMediaResponseDto
{
    public Guid Id { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public string MediaType { get; set; } = string.Empty;
    public int Position { get; set; }
}