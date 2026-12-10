using Instagram.Application.Features.Comments.DTOs;

namespace Instagram.Application.Interfaces.Services;

public interface ICommentService
{
    Task<CommentResponseDto> AddCommentAsync(
        Guid userId,
        Guid postId,
        CreateCommentRequestDto request);

    Task<List<CommentResponseDto>> GetCommentsAsync(Guid postId);

    Task DeleteCommentAsync(Guid userId, Guid commentId);
}