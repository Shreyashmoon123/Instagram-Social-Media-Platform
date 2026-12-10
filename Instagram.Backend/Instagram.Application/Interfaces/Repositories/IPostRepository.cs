using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IPostRepository
{
    Task AddAsync(Post post);
    Task<Post?> GetByIdAsync(Guid postId);
    Task<List<Post>> GetByUserIdAsync(Guid userId);
    Task SaveChangesAsync();
    Task DeleteAsync(Post post);
}