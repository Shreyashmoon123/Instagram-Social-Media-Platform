using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class FollowRequestRepository : IFollowRequestRepository
{
    private readonly InstagramDbContext _context;

    public FollowRequestRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public Task<FollowRequest?> GetByIdAsync(Guid requestId)
    {
        return _context.FollowRequests
            .Include(r => r.Requester)
            .FirstOrDefaultAsync(r => r.Id == requestId);
    }

    public Task<FollowRequest?> GetPendingRequestAsync(
        Guid requesterId,
        Guid targetId)
    {
        return _context.FollowRequests.FirstOrDefaultAsync(r =>
            r.RequesterUserId == requesterId &&
            r.TargetUserId == targetId &&
            r.Status == "Pending");
    }

    public async Task AddAsync(FollowRequest request)
    {
        await _context.FollowRequests.AddAsync(request);
        await _context.SaveChangesAsync();
    }

    public Task<List<FollowRequest>> GetPendingRequestsAsync(Guid targetId)
    {
        return _context.FollowRequests
            .Include(r => r.Requester)
            .Where(r => r.TargetUserId == targetId && r.Status == "Pending")
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}