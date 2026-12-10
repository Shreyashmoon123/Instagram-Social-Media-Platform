using Instagram.Application.Features.Posts.DTOs;

namespace Instagram.Application.Interfaces.Services;

public interface IPostService
{
    Task<PostResponseDto> CreatePostAsync(
        Guid userId,
        CreatePostRequestDto request);

    Task<PostResponseDto?> GetPostByIdAsync(Guid postId);

    Task<List<PostResponseDto>> GetMyPostsAsync(Guid userId);

    Task<PostResponseDto> UpdatePostAsync(
        Guid userId,
        Guid postId,
        UpdatePostRequestDto request);

    Task DeletePostAsync(Guid userId, Guid postId);
}