using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IHomeFeedRepository
{
    Task<List<Post>> GetFeedAsync(Guid userId, int pageNumber, int pageSize);
    Task<int> GetFeedCountAsync(Guid userId);
}