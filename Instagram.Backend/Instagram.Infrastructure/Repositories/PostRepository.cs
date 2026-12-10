using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class PostRepository : IPostRepository
{
    private readonly InstagramDbContext _context;

    public PostRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Post post)
    {
        await _context.Posts.AddAsync(post);
        await _context.SaveChangesAsync();
    }

    public Task<Post?> GetByIdAsync(Guid postId)
    {
        return _context.Posts
            .Include(p => p.User)
            .Include(p => p.Media)
            .FirstOrDefaultAsync(p => p.Id == postId);
    }

    public Task<List<Post>> GetByUserIdAsync(Guid userId)
    {
        return _context.Posts
            .Include(p => p.User)
            .Include(p => p.Media)
            .Where(p => p.UserId == userId && !p.IsArchived)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Post post)
    {
        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
    }
}