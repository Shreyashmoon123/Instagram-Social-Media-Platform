using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class SavedPostRepository : ISavedPostRepository
{
    private readonly InstagramDbContext _context;

    public SavedPostRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public Task<bool> PostExistsAsync(Guid postId)
    {
        return _context.Posts.AnyAsync(p => p.Id == postId);
    }

    public Task<bool> ExistsAsync(Guid userId, Guid postId)
    {
        return _context.SavedPosts.AnyAsync(s =>
            s.UserId == userId &&
            s.PostId == postId);
    }

    public Task<SavedPost?> GetSavedPostAsync(Guid userId, Guid postId)
    {
        return _context.SavedPosts
            .Include(s => s.Post)
                .ThenInclude(p => p.User)
                    .ThenInclude(u => u.Profile)
            .Include(s => s.Post)
                .ThenInclude(p => p.Media)
            .FirstOrDefaultAsync(s =>
                s.UserId == userId &&
                s.PostId == postId);
    }

    public async Task AddAsync(SavedPost savedPost)
    {
        await _context.SavedPosts.AddAsync(savedPost);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(SavedPost savedPost)
    {
        _context.SavedPosts.Remove(savedPost);
        await _context.SaveChangesAsync();
    }

    public Task<List<SavedPost>> GetSavedPostsAsync(Guid userId)
    {
        return _context.SavedPosts
            .Where(s => s.UserId == userId)
            .Include(s => s.Post)
                .ThenInclude(p => p.User)
                    .ThenInclude(u => u.Profile)
            .Include(s => s.Post)
                .ThenInclude(p => p.Media)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }
}