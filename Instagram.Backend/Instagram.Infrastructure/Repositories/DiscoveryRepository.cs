using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class DiscoveryRepository : IDiscoveryRepository
{
    private readonly InstagramDbContext _context;

    public DiscoveryRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> SearchUsersAsync(Guid currentUserId, string query, int pageNumber, int pageSize)
    {
        return await _context.Users
            .Include(u => u.Profile)
            .Where(u =>
                u.Id != currentUserId &&
                u.IsActive &&
                (u.UserName.Contains(query) ||
                 (u.Profile != null && u.Profile.FullName != null &&
                  u.Profile.FullName.Contains(query))) &&
                !_context.Blocks.Any(b =>
                    (b.BlockerUserId == currentUserId && b.BlockedUserId == u.Id) ||
                    (b.BlockerUserId == u.Id && b.BlockedUserId == currentUserId)))
            .OrderBy(u => u.UserName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetSearchUsersCountAsync(Guid currentUserId, string query)
    {
        return await _context.Users
            .Where(u =>
                u.Id != currentUserId &&
                u.IsActive &&
                (u.UserName.Contains(query) ||
                 (u.Profile != null && u.Profile.FullName != null &&
                  u.Profile.FullName.Contains(query))) &&
                !_context.Blocks.Any(b =>
                    (b.BlockerUserId == currentUserId && b.BlockedUserId == u.Id) ||
                    (b.BlockerUserId == u.Id && b.BlockedUserId == currentUserId)))
            .CountAsync();
    }

    public async Task<List<Post>> SearchPostsAsync(Guid currentUserId, string query, int pageNumber, int pageSize)
    {
        return await VisiblePosts(currentUserId)
            .Where(p => p.Caption.Contains(query))
            .Include(p => p.User).ThenInclude(u => u.Profile)
            .Include(p => p.Media)
            .Include(p => p.Likes)
            .Include(p => p.Comments)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetSearchPostsCountAsync(Guid currentUserId, string query)
    {
        return await VisiblePosts(currentUserId)
            .Where(p => p.Caption.Contains(query))
            .CountAsync();
    }

    public async Task<List<Post>> GetExplorePostsAsync(Guid currentUserId, int pageNumber, int pageSize)
    {
        return await VisiblePosts(currentUserId)
            .Include(p => p.User).ThenInclude(u => u.Profile)
            .Include(p => p.Media)
            .Include(p => p.Likes)
            .Include(p => p.Comments)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetExplorePostsCountAsync(Guid currentUserId)
    {
        return await VisiblePosts(currentUserId).CountAsync();
    }

    public async Task<List<User>> GetSuggestedUsersAsync(Guid currentUserId, int pageNumber, int pageSize)
    {
        return await _context.Users
            .Include(u => u.Profile)
            .Where(u =>
                u.Id != currentUserId &&
                u.IsActive &&
                !_context.Follows.Any(f =>
                    f.FollowerUserId == currentUserId &&
                    f.FollowedUserId == u.Id) &&
                !_context.Blocks.Any(b =>
                    (b.BlockerUserId == currentUserId && b.BlockedUserId == u.Id) ||
                    (b.BlockerUserId == u.Id && b.BlockedUserId == currentUserId)))
            .OrderByDescending(u => u.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetSuggestedUsersCountAsync(Guid currentUserId)
    {
        return await _context.Users
            .Where(u =>
                u.Id != currentUserId &&
                u.IsActive &&
                !_context.Follows.Any(f =>
                    f.FollowerUserId == currentUserId &&
                    f.FollowedUserId == u.Id) &&
                !_context.Blocks.Any(b =>
                    (b.BlockerUserId == currentUserId && b.BlockedUserId == u.Id) ||
                    (b.BlockerUserId == u.Id && b.BlockedUserId == currentUserId)))
            .CountAsync();
    }

    public async Task<List<Post>> GetPopularPostsAsync(Guid currentUserId, int pageNumber, int pageSize)
    {
        return await VisiblePosts(currentUserId)
            .Include(p => p.User).ThenInclude(u => u.Profile)
            .Include(p => p.Media)
            .Include(p => p.Likes)
            .Include(p => p.Comments)
            .OrderByDescending(p => p.Likes.Count)
            .ThenByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetPopularPostsCountAsync(Guid currentUserId)
    {
        return await VisiblePosts(currentUserId).CountAsync();
    }

    public async Task<bool> IsFollowingAsync(Guid currentUserId, Guid userId)
    {
        return await _context.Follows.AnyAsync(f =>
            f.FollowerUserId == currentUserId &&
            f.FollowedUserId == userId);
    }

    private IQueryable<Post> VisiblePosts(Guid currentUserId)
    {
        return _context.Posts
            .Where(p =>
                !p.IsArchived &&
                p.User.IsActive &&
                (p.UserId == currentUserId ||
                 _context.Follows.Any(f =>
                     f.FollowerUserId == currentUserId &&
                     f.FollowedUserId == p.UserId) ||
                 !_context.UserSettings.Any(s =>
                     s.UserId == p.UserId &&
                     s.IsPrivateAccount)) &&
                !_context.Blocks.Any(b =>
                    (b.BlockerUserId == currentUserId && b.BlockedUserId == p.UserId) ||
                    (b.BlockerUserId == p.UserId && b.BlockedUserId == currentUserId)));
    }
}