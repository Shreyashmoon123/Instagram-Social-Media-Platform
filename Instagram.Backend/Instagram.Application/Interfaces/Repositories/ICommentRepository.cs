using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface ICommentRepository
{
    Task AddAsync(Comment comment);
    Task<Comment?> GetByIdAsync(Guid commentId);
    Task<List<Comment>> GetByPostIdAsync(Guid postId);
    Task DeleteAsync(Comment comment);
}