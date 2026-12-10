using Instagram.Application.Features.Posts.DTOs;

namespace Instagram.Application.Interfaces.Services;

public interface ISavedPostService
{
    Task<SavedPostResponseDto> SavePostAsync(Guid userId, Guid postId);
    Task UnsavePostAsync(Guid userId, Guid postId);
    Task<List<SavedPostResponseDto>> GetSavedPostsAsync(Guid userId);
    Task<bool> IsPostSavedAsync(Guid userId, Guid postId);
}