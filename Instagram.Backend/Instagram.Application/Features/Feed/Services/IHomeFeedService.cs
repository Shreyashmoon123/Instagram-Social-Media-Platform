using Instagram.Application.Features.Feed.DTOs;

namespace Instagram.Application.Features.Feed.Services;

public interface IHomeFeedService
{
    Task<FeedResponseDto> GetFeedAsync(Guid userId, int pageNumber, int pageSize);
}