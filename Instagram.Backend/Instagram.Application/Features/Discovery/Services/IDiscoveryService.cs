using Instagram.Application.Features.Discovery.DTOs;

namespace Instagram.Application.Features.Discovery.Services;

public interface IDiscoveryService
{
    Task<DiscoveryPageResponseDto<DiscoveryUserResponseDto>> SearchUsersAsync(Guid userId, string query, int pageNumber, int pageSize);
    Task<DiscoveryPageResponseDto<DiscoveryPostResponseDto>> SearchPostsAsync(Guid userId, string query, int pageNumber, int pageSize);
    Task<DiscoveryPageResponseDto<DiscoveryPostResponseDto>> GetExplorePostsAsync(Guid userId, int pageNumber, int pageSize);
    Task<DiscoveryPageResponseDto<DiscoveryUserResponseDto>> GetSuggestedUsersAsync(Guid userId, int pageNumber, int pageSize);
    Task<DiscoveryPageResponseDto<DiscoveryPostResponseDto>> GetPopularPostsAsync(Guid userId, int pageNumber, int pageSize);
}