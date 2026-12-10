using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class LikeRepository : ILikeRepository
{
    private readonly InstagramDbContext _context;

    public LikeRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExistsAsync(Guid userId, Guid postId)
    {
        return _context.Likes.AnyAsync(
            l => l.UserId == userId && l.PostId == postId);
    }

    public async Task AddAsync(Like like)
    {
        await _context.Likes.AddAsync(like);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Guid userId, Guid postId)
    {
        var like = await _context.Likes.FirstOrDefaultAsync(
            l => l.UserId == userId && l.PostId == postId);

        if (like != null)
        {
            _context.Likes.Remove(like);
            await _context.SaveChangesAsync();
        }
    }

    public Task<int> GetLikeCountAsync(Guid postId)
    {
        return _context.Likes.CountAsync(l => l.PostId == postId);
    }
}