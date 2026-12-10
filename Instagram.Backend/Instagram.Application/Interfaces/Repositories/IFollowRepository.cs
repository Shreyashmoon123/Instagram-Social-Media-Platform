using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IFollowRepository
{
    Task<bool> ExistsAsync(Guid followerId, Guid followedId);
    Task AddAsync(Follow follow);
    Task RemoveAsync(Guid followerId, Guid followedId);
    Task<List<User>> GetFollowersAsync(Guid userId);
    Task<List<User>> GetFollowingAsync(Guid userId);
}