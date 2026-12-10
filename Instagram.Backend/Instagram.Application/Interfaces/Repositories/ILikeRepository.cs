using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface ILikeRepository
{
    Task<bool> ExistsAsync(Guid userId, Guid postId);
    Task AddAsync(Like like);
    Task RemoveAsync(Guid userId, Guid postId);
    Task<int> GetLikeCountAsync(Guid postId);
}