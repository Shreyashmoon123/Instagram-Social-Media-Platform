using Instagram.Application.Features.Followers.DTOs;

namespace Instagram.Application.Interfaces.Services;

public interface IFollowService
{
    Task<string> FollowUserAsync(Guid followerId, Guid followedId);
    Task UnfollowUserAsync(Guid followerId, Guid followedId);
    Task<List<FollowUserResponseDto>> GetFollowersAsync(Guid userId);
    Task<List<FollowUserResponseDto>> GetFollowingAsync(Guid userId);
    Task<List<FollowRequestResponseDto>> GetPendingRequestsAsync(Guid userId);
    Task AcceptRequestAsync(Guid userId, Guid requestId);
    Task RejectRequestAsync(Guid userId, Guid requestId);
}