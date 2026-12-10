using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IFollowRequestRepository
{
    Task<FollowRequest?> GetByIdAsync(Guid requestId);
    Task<FollowRequest?> GetPendingRequestAsync(Guid requesterId, Guid targetId);
    Task AddAsync(FollowRequest request);
    Task<List<FollowRequest>> GetPendingRequestsAsync(Guid targetId);
    Task SaveChangesAsync();
}