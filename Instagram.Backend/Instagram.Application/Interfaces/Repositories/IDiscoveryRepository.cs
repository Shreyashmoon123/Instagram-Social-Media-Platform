using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IDiscoveryRepository
{
    Task<List<User>> SearchUsersAsync(Guid currentUserId, string query, int pageNumber, int pageSize);
    Task<int> GetSearchUsersCountAsync(Guid currentUserId, string query);
    Task<List<Post>> SearchPostsAsync(Guid currentUserId, string query, int pageNumber, int pageSize);
    Task<int> GetSearchPostsCountAsync(Guid currentUserId, string query);
    Task<List<Post>> GetExplorePostsAsync(Guid currentUserId, int pageNumber, int pageSize);
    Task<int> GetExplorePostsCountAsync(Guid currentUserId);
    Task<List<User>> GetSuggestedUsersAsync(Guid currentUserId, int pageNumber, int pageSize);
    Task<int> GetSuggestedUsersCountAsync(Guid currentUserId);
    Task<List<Post>> GetPopularPostsAsync(Guid currentUserId, int pageNumber, int pageSize);
    Task<int> GetPopularPostsCountAsync(Guid currentUserId);
    Task<bool> IsFollowingAsync(Guid currentUserId, Guid userId);
}