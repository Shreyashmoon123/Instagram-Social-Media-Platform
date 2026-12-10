using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid userId);
    Task<User?> GetByEmailAsync(string email);

    Task<User?> GetByUserNameAsync(string userName);

    Task<User?> GetByEmailOrUserNameAsync(string value);

    Task AddAsync(User user);
}