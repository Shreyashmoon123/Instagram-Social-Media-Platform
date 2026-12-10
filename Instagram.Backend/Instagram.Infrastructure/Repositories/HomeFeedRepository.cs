using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class HomeFeedRepository : IHomeFeedRepository
{
    private readonly InstagramDbContext _context;

    public HomeFeedRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public async Task<List<Post>> GetFeedAsync(
        Guid userId,
        int pageNumber,
        int pageSize)
    {
        return await BuildFeedQuery(userId)
            .Include(p => p.User)
            .ThenInclude(u => u.Profile)
            .Include(p => p.Media)
            .Include(p => p.Likes)
            .Include(p => p.Comments)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetFeedCountAsync(Guid userId)
    {
        return await BuildFeedQuery(userId).CountAsync();
    }

    private IQueryable<Post> BuildFeedQuery(Guid userId)
    {
        return _context.Posts
            .Where(p =>
                !p.IsArchived &&
                p.User.IsActive &&
                (p.UserId == userId ||
                 _context.Follows.Any(f =>
                     f.FollowerUserId == userId &&
                     f.FollowedUserId == p.UserId)));
    }
}