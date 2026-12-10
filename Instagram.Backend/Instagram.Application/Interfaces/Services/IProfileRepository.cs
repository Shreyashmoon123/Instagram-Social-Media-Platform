using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IProfileRepository
{
    Task<UserProfile?> GetByUserIdAsync(Guid userId);
    Task SaveChangesAsync();
}