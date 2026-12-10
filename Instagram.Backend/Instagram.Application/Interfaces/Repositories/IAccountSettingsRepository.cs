using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IAccountSettingsRepository
{
    Task<User?> GetUserWithSettingsAsync(Guid userId);
    Task SaveChangesAsync();
}