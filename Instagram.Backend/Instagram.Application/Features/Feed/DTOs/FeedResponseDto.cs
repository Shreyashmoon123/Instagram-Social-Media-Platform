namespace Instagram.Application.Features.Feed.DTOs;

public class FeedResponseDto
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPosts { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
    public List<FeedPostResponseDto> Posts { get; set; } = new();
}