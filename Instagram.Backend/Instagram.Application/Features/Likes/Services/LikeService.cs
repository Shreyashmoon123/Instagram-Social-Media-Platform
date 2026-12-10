using Instagram.Application.Features.Likes.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;
using Instagram.Domain.Enums;

namespace Instagram.Application.Features.Likes.Services;

public class LikeService : ILikeService
{
    private readonly ILikeRepository _likeRepository;
    private readonly IPostRepository _postRepository;
    private readonly INotificationService _notificationService;

    public LikeService(
        ILikeRepository likeRepository,
        IPostRepository postRepository,
        INotificationService notificationService)
    {
        _likeRepository = likeRepository;
        _postRepository = postRepository;
        _notificationService = notificationService;
    }

    public async Task<LikeResponseDto> LikePostAsync(
        Guid userId,
        Guid postId)
    {
        var post = await _postRepository.GetByIdAsync(postId);

        if (post == null)
            throw new InvalidOperationException("Post not found.");

        var alreadyLiked = await _likeRepository.ExistsAsync(userId, postId);

        if (!alreadyLiked)
        {
            var like = new Like
            {
                UserId = userId,
                PostId = postId,
                CreatedAt = DateTime.UtcNow
            };

            await _likeRepository.AddAsync(like);

            await _notificationService.CreateAsync(
                post.UserId,
                userId,
                NotificationType.Like,
                postId);
        }

        var count = await _likeRepository.GetLikeCountAsync(postId);

        return new LikeResponseDto
        {
            PostId = postId,
            LikeCount = count,
            IsLikedByCurrentUser = true
        };
    }

    public async Task<LikeResponseDto> UnlikePostAsync(
        Guid userId,
        Guid postId)
    {
        await _likeRepository.RemoveAsync(userId, postId);

        var count = await _likeRepository.GetLikeCountAsync(postId);

        return new LikeResponseDto
        {
            PostId = postId,
            LikeCount = count,
            IsLikedByCurrentUser = false
        };
    }

    public async Task<LikeResponseDto> GetLikeStatusAsync(
        Guid userId,
        Guid postId)
    {
        var count = await _likeRepository.GetLikeCountAsync(postId);
        var isLiked = await _likeRepository.ExistsAsync(userId, postId);

        return new LikeResponseDto
        {
            PostId = postId,
            LikeCount = count,
            IsLikedByCurrentUser = isLiked
        };
    }
}