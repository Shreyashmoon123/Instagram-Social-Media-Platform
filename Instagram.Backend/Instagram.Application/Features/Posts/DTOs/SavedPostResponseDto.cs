namespace Instagram.Application.Features.Posts.DTOs;

public class SavedPostResponseDto
{
    public Guid PostId { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime SavedAt { get; set; }
    public List<PostMediaResponseDto> Media { get; set; } = [];
}