using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IBlockRepository
{
    Task<bool> ExistsAsync(Guid blockerId, Guid blockedId);
    Task AddAsync(Block block);
    Task RemoveAsync(Guid blockerId, Guid blockedId);
    Task<List<User>> GetBlockedUsersAsync(Guid blockerId);
}