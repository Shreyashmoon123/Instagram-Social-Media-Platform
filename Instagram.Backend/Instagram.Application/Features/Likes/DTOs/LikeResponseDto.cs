namespace Instagram.Application.Features.Likes.DTOs;

public class LikeResponseDto
{
    public Guid PostId { get; set; }
    public int LikeCount { get; set; }
    public bool IsLikedByCurrentUser { get; set; }
}