using Instagram.Application.Features.Posts.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;

namespace Instagram.Application.Features.Posts.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _postRepository;

    public PostService(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }

    public async Task<PostResponseDto> CreatePostAsync(
        Guid userId,
        CreatePostRequestDto request)
    {
        if (request.Media.Count == 0)
            throw new InvalidOperationException("At least one media item is required.");

        if (request.Media.Any(m =>
            string.IsNullOrWhiteSpace(m.MediaUrl) ||
            !new[] { "Image", "Video" }.Contains(m.MediaType)))
            throw new InvalidOperationException("Invalid media details.");

        var post = new Post
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Caption = request.Caption,
            IsArchived = false,
            CreatedAt = DateTime.UtcNow,
            Media = request.Media.Select((media, index) => new PostMedia
            {
                Id = Guid.NewGuid(),
                MediaUrl = media.MediaUrl,
                MediaType = media.MediaType,
                Position = index,
                CreatedAt = DateTime.UtcNow
            }).ToList()
        };

        await _postRepository.AddAsync(post);

        var savedPost = await _postRepository.GetByIdAsync(post.Id);

        return MapToResponse(savedPost!);
    }

    public async Task<PostResponseDto?> GetPostByIdAsync(Guid postId)
    {
        var post = await _postRepository.GetByIdAsync(postId);

        return post == null ? null : MapToResponse(post);
    }

    public async Task<List<PostResponseDto>> GetMyPostsAsync(Guid userId)
    {
        var posts = await _postRepository.GetByUserIdAsync(userId);

        return posts.Select(MapToResponse).ToList();
    }

    public async Task<PostResponseDto> UpdatePostAsync(
        Guid userId,
        Guid postId,
        UpdatePostRequestDto request)
    {
        var post = await _postRepository.GetByIdAsync(postId);

        if (post == null)
            throw new KeyNotFoundException("Post not found.");

        if (post.UserId != userId)
            throw new UnauthorizedAccessException("You cannot update this post.");

        post.Caption = request.Caption;
        post.UpdatedAt = DateTime.UtcNow;

        await _postRepository.SaveChangesAsync();

        return MapToResponse(post);
    }

    public async Task DeletePostAsync(Guid userId, Guid postId)
    {
        var post = await _postRepository.GetByIdAsync(postId);

        if (post == null)
            throw new KeyNotFoundException("Post not found.");

        if (post.UserId != userId)
            throw new UnauthorizedAccessException("You cannot delete this post.");

        await _postRepository.DeleteAsync(post);
    }

    private static PostResponseDto MapToResponse(Post post)
    {
        return new PostResponseDto
        {
            Id = post.Id,
            UserId = post.UserId,
            UserName = post.User.UserName,
            Caption = post.Caption,
            CreatedAt = post.CreatedAt,
            Media = post.Media
                .OrderBy(m => m.Position)
                .Select(m => new PostMediaResponseDto
                {
                    Id = m.Id,
                    MediaUrl = m.MediaUrl,
                    MediaType = m.MediaType,
                    Position = m.Position
                })
                .ToList()
        };
    }
}