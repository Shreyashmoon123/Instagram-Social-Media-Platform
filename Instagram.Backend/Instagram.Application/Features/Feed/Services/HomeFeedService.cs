using Instagram.Application.Features.Feed.DTOs;
using Instagram.Application.Interfaces.Repositories;

namespace Instagram.Application.Features.Feed.Services;

public class HomeFeedService : IHomeFeedService
{
    private readonly IHomeFeedRepository _homeFeedRepository;

    public HomeFeedService(IHomeFeedRepository homeFeedRepository)
    {
        _homeFeedRepository = homeFeedRepository;
    }

    public async Task<FeedResponseDto> GetFeedAsync(
        Guid userId,
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentException("Page number must be greater than zero.");

        if (pageSize < 1 || pageSize > 50)
            throw new ArgumentException("Page size must be between 1 and 50.");

        var totalPosts = await _homeFeedRepository.GetFeedCountAsync(userId);

        var posts = await _homeFeedRepository.GetFeedAsync(
            userId,
            pageNumber,
            pageSize);

        var totalPages = (int)Math.Ceiling(totalPosts / (double)pageSize);

        return new FeedResponseDto
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPosts = totalPosts,
            TotalPages = totalPages,
            HasPreviousPage = pageNumber > 1,
            HasNextPage = pageNumber < totalPages,
            Posts = posts.Select(p => new FeedPostResponseDto
            {
                Id = p.Id,
                UserId = p.UserId,
                UserName = p.User.UserName,
                ProfileImageUrl = p.User.Profile?.ProfileImageUrl,
                Caption = p.Caption,
                CreatedAt = p.CreatedAt,
                LikeCount = p.Likes.Count,
                CommentCount = p.Comments.Count,
                IsLikedByCurrentUser = p.Likes.Any(l => l.UserId == userId),
                Media = p.Media
                    .OrderBy(m => m.Position)
                    .Select(m => new FeedPostMediaResponseDto
                    {
                        Id = m.Id,
                        MediaUrl = m.MediaUrl,
                        MediaType = m.MediaType,
                        Position = m.Position
                    })
                    .ToList()
            }).ToList()
        };
    }
}