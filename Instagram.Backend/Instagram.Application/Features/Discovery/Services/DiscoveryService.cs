using Instagram.Application.Features.Discovery.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;

namespace Instagram.Application.Features.Discovery.Services;

public class DiscoveryService : IDiscoveryService
{
    private readonly IDiscoveryRepository _repository;

    public DiscoveryService(IDiscoveryRepository repository)
    {
        _repository = repository;
    }

    public async Task<DiscoveryPageResponseDto<DiscoveryUserResponseDto>> SearchUsersAsync(
        Guid userId, string query, int pageNumber, int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Search query is required.");

        query = query.Trim();

        var total = await _repository.GetSearchUsersCountAsync(userId, query);
        var users = await _repository.SearchUsersAsync(userId, query, pageNumber, pageSize);

        var items = new List<DiscoveryUserResponseDto>();

        foreach (var user in users)
            items.Add(await MapUserAsync(user, userId));

        return CreatePage(items, total, pageNumber, pageSize);
    }

    public async Task<DiscoveryPageResponseDto<DiscoveryPostResponseDto>> SearchPostsAsync(
        Guid userId, string query, int pageNumber, int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Search query is required.");

        query = query.Trim();

        var total = await _repository.GetSearchPostsCountAsync(userId, query);
        var posts = await _repository.SearchPostsAsync(userId, query, pageNumber, pageSize);

        return CreatePage(
            posts.Select(p => MapPost(p, userId)).ToList(),
            total,
            pageNumber,
            pageSize);
    }

    public async Task<DiscoveryPageResponseDto<DiscoveryPostResponseDto>> GetExplorePostsAsync(
        Guid userId, int pageNumber, int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        var total = await _repository.GetExplorePostsCountAsync(userId);
        var posts = await _repository.GetExplorePostsAsync(userId, pageNumber, pageSize);

        return CreatePage(
            posts.Select(p => MapPost(p, userId)).ToList(),
            total,
            pageNumber,
            pageSize);
    }

    public async Task<DiscoveryPageResponseDto<DiscoveryUserResponseDto>> GetSuggestedUsersAsync(
        Guid userId, int pageNumber, int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        var total = await _repository.GetSuggestedUsersCountAsync(userId);
        var users = await _repository.GetSuggestedUsersAsync(userId, pageNumber, pageSize);

        var items = new List<DiscoveryUserResponseDto>();

        foreach (var user in users)
            items.Add(await MapUserAsync(user, userId));

        return CreatePage(items, total, pageNumber, pageSize);
    }

    public async Task<DiscoveryPageResponseDto<DiscoveryPostResponseDto>> GetPopularPostsAsync(
        Guid userId, int pageNumber, int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        var total = await _repository.GetPopularPostsCountAsync(userId);
        var posts = await _repository.GetPopularPostsAsync(userId, pageNumber, pageSize);

        return CreatePage(
            posts.Select(p => MapPost(p, userId)).ToList(),
            total,
            pageNumber,
            pageSize);
    }

    private async Task<DiscoveryUserResponseDto> MapUserAsync(User user, Guid currentUserId)
    {
        return new DiscoveryUserResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName,
            FullName = user.Profile?.FullName,
            Bio = user.Profile?.Bio,
            ProfileImageUrl = user.Profile?.ProfileImageUrl,
            IsFollowing = await _repository.IsFollowingAsync(currentUserId, user.Id)
        };
    }

    private static DiscoveryPostResponseDto MapPost(Post post, Guid currentUserId)
    {
        return new DiscoveryPostResponseDto
        {
            Id = post.Id,
            UserId = post.UserId,
            UserName = post.User.UserName,
            ProfileImageUrl = post.User.Profile?.ProfileImageUrl,
            Caption = post.Caption,
            CreatedAt = post.CreatedAt,
            LikeCount = post.Likes.Count,
            CommentCount = post.Comments.Count,
            IsLikedByCurrentUser = post.Likes.Any(l => l.UserId == currentUserId),
            Media = post.Media
                .OrderBy(m => m.Position)
                .Select(m => new DiscoveryPostMediaResponseDto
                {
                    Id = m.Id,
                    MediaUrl = m.MediaUrl,
                    MediaType = m.MediaType,
                    Position = m.Position
                })
                .ToList()
        };
    }

    private static DiscoveryPageResponseDto<T> CreatePage<T>(
        List<T> items, int total, int pageNumber, int pageSize)
    {
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);

        return new DiscoveryPageResponseDto<T>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = total,
            TotalPages = totalPages,
            HasPreviousPage = pageNumber > 1,
            HasNextPage = pageNumber < totalPages,
            Items = items
        };
    }

    private static void ValidatePagination(int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentException("Page number must be greater than zero.");

        if (pageSize < 1 || pageSize > 50)
            throw new ArgumentException("Page size must be between 1 and 50.");
    }
}