using Instagram.Application.Features.Likes.DTOs;

namespace Instagram.Application.Interfaces.Services;

public interface ILikeService
{
    Task<LikeResponseDto> LikePostAsync(Guid userId, Guid postId);
    Task<LikeResponseDto> UnlikePostAsync(Guid userId, Guid postId);
    Task<LikeResponseDto> GetLikeStatusAsync(Guid userId, Guid postId);
}