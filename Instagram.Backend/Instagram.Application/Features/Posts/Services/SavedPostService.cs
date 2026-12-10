using Instagram.Application.Features.Posts.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;

namespace Instagram.Application.Features.Posts.Services;

public class SavedPostService : ISavedPostService
{
    private readonly ISavedPostRepository _savedPostRepository;

    public SavedPostService(ISavedPostRepository savedPostRepository)
    {
        _savedPostRepository = savedPostRepository;
    }

    public async Task<SavedPostResponseDto> SavePostAsync(
        Guid userId,
        Guid postId)
    {
        var postExists = await _savedPostRepository.PostExistsAsync(postId);

        if (!postExists)
            throw new InvalidOperationException("Post not found.");

        var alreadySaved = await _savedPostRepository.ExistsAsync(userId, postId);

        if (alreadySaved)
            throw new InvalidOperationException("Post is already saved.");

        var savedPost = new SavedPost
        {
            UserId = userId,
            PostId = postId,
            CreatedAt = DateTime.UtcNow
        };

        await _savedPostRepository.AddAsync(savedPost);

        var result = await _savedPostRepository.GetSavedPostAsync(userId, postId);

        return MapToDto(result!);
    }

    public async Task UnsavePostAsync(Guid userId, Guid postId)
    {
        var savedPost = await _savedPostRepository.GetSavedPostAsync(userId, postId);

        if (savedPost == null)
            throw new InvalidOperationException("Saved post not found.");

        await _savedPostRepository.RemoveAsync(savedPost);
    }

    public async Task<List<SavedPostResponseDto>> GetSavedPostsAsync(Guid userId)
    {
        var savedPosts = await _savedPostRepository.GetSavedPostsAsync(userId);

        return savedPosts.Select(MapToDto).ToList();
    }

    public Task<bool> IsPostSavedAsync(Guid userId, Guid postId)
    {
        return _savedPostRepository.ExistsAsync(userId, postId);
    }

    private static SavedPostResponseDto MapToDto(SavedPost savedPost)
    {
        return new SavedPostResponseDto
        {
            PostId = savedPost.PostId,
            UserId = savedPost.Post.UserId,
            UserName = savedPost.Post.User.UserName,
            Caption = savedPost.Post.Caption,
            CreatedAt = savedPost.Post.CreatedAt,
            SavedAt = savedPost.CreatedAt,
            Media = savedPost.Post.Media
                .OrderBy(m => m.Position)
                .Select(m => new PostMediaResponseDto
                {
                    Id = m.Id,
                    MediaUrl = m.MediaUrl,
                    MediaType = m.MediaType,
                    Position = m.Position
                }).ToList()
        };
    }
}