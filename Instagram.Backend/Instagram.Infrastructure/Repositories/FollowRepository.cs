
using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class FollowRepository : IFollowRepository
{
    private readonly InstagramDbContext _context;

    public FollowRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExistsAsync(Guid followerId, Guid followedId)
    {
        return _context.Follows.AnyAsync(f =>
            f.FollowerUserId == followerId &&
            f.FollowedUserId == followedId);
    }

    public async Task AddAsync(Follow follow)
    {
        await _context.Follows.AddAsync(follow);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Guid followerId, Guid followedId)
    {
        var follow = await _context.Follows.FirstOrDefaultAsync(f =>
            f.FollowerUserId == followerId &&
            f.FollowedUserId == followedId);

        if (follow != null)
        {
            _context.Follows.Remove(follow);
            await _context.SaveChangesAsync();
        }
    }

    public Task<List<User>> GetFollowersAsync(Guid userId)
    {
        return _context.Users
            .Include(u => u.Profile)
            .Where(u => _context.Follows.Any(f =>
                f.FollowedUserId == userId &&
                f.FollowerUserId == u.Id))
            .ToListAsync();
    }

    public Task<List<User>> GetFollowingAsync(Guid userId)
    {
        return _context.Users
            .Include(u => u.Profile)
            .Where(u => _context.Follows.Any(f =>
                f.FollowerUserId == userId &&
                f.FollowedUserId == u.Id))
            .ToListAsync();
    }
}
