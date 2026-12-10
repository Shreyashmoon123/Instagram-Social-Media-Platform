using Instagram.Application.Features.Comments.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;
using Instagram.Domain.Enums;

namespace Instagram.Application.Features.Comments.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPostRepository _postRepository;
    private readonly INotificationService _notificationService;

    public CommentService(
        ICommentRepository commentRepository,
        IPostRepository postRepository,
        INotificationService notificationService)
    {
        _commentRepository = commentRepository;
        _postRepository = postRepository;
        _notificationService = notificationService;
    }

    public async Task<CommentResponseDto> AddCommentAsync(
        Guid userId,
        Guid postId,
        CreateCommentRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            throw new InvalidOperationException("Comment cannot be empty.");

        var post = await _postRepository.GetByIdAsync(postId);

        if (post == null)
            throw new InvalidOperationException("Post not found.");

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PostId = postId,
            Content = request.Content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _commentRepository.AddAsync(comment);

        await _notificationService.CreateAsync(
            post.UserId,
            userId,
            NotificationType.Comment,
            postId,
            comment.Id);

        var savedComment = await _commentRepository.GetByIdAsync(comment.Id);

        return new CommentResponseDto
        {
            Id = savedComment!.Id,
            PostId = savedComment.PostId,
            UserId = savedComment.UserId,
            UserName = savedComment.User.UserName,
            Content = savedComment.Content,
            CreatedAt = savedComment.CreatedAt
        };
    }

    public async Task<List<CommentResponseDto>> GetCommentsAsync(Guid postId)
    {
        var comments = await _commentRepository.GetByPostIdAsync(postId);

        return comments.Select(comment => new CommentResponseDto
        {
            Id = comment.Id,
            PostId = comment.PostId,
            UserId = comment.UserId,
            UserName = comment.User.UserName,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt
        }).ToList();
    }

    public async Task DeleteCommentAsync(Guid userId, Guid commentId)
    {
        var comment = await _commentRepository.GetByIdAsync(commentId);

        if (comment == null)
            throw new InvalidOperationException("Comment not found.");

        if (comment.UserId != userId)
            throw new InvalidOperationException(
                "You can only delete your own comments.");

        await _commentRepository.DeleteAsync(comment);
    }
}