using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface ISavedPostRepository
{
    Task<bool> PostExistsAsync(Guid postId);
    Task<bool> ExistsAsync(Guid userId, Guid postId);
    Task<SavedPost?> GetSavedPostAsync(Guid userId, Guid postId);
    Task AddAsync(SavedPost savedPost);
    Task RemoveAsync(SavedPost savedPost);
    Task<List<SavedPost>> GetSavedPostsAsync(Guid userId);
}