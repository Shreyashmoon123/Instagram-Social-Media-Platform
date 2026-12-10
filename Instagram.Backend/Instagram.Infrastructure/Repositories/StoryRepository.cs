using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class StoryRepository : IStoryRepository
{
    private readonly InstagramDbContext _context;

    public StoryRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Story story)
    {
        await _context.Stories.AddAsync(story);
        await _context.SaveChangesAsync();
    }

    public Task<Story?> GetByIdAsync(Guid storyId)
    {
        return _context.Stories
            .Include(s => s.User)
                .ThenInclude(u => u.Profile)
            .Include(s => s.Views)
            .FirstOrDefaultAsync(s => s.Id == storyId);
    }

    public Task<List<Story>> GetFeedAsync(Guid userId)
    {
        var followingUserIds = _context.Follows
            .Where(f => f.FollowerUserId == userId)
            .Select(f => f.FollowedUserId);

        return _context.Stories
            .Include(s => s.User)
                .ThenInclude(u => u.Profile)
            .Include(s => s.Views)
            .Where(s =>
                s.ExpiresAt > DateTime.UtcNow &&
                (s.UserId == userId || followingUserIds.Contains(s.UserId)))
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public Task<List<Story>> GetUserStoriesAsync(Guid userId)
    {
        return _context.Stories
            .Include(s => s.User)
                .ThenInclude(u => u.Profile)
            .Include(s => s.Views)
            .Where(s =>
                s.UserId == userId &&
                s.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public Task<bool> HasViewedAsync(Guid storyId, Guid viewerUserId)
    {
        return _context.StoryViews.AnyAsync(v =>
            v.StoryId == storyId &&
            v.ViewerUserId == viewerUserId);
    }

    public async Task AddViewAsync(StoryView storyView)
    {
        await _context.StoryViews.AddAsync(storyView);
        await _context.SaveChangesAsync();
    }

    public Task<List<StoryView>> GetViewersAsync(Guid storyId)
    {
        return _context.StoryViews
            .Include(v => v.Viewer)
                .ThenInclude(u => u.Profile)
            .Where(v => v.StoryId == storyId)
            .OrderByDescending(v => v.ViewedAt)
            .ToListAsync();
    }

    public async Task DeleteAsync(Story story)
    {
        _context.Stories.Remove(story);
        await _context.SaveChangesAsync();
    }
}