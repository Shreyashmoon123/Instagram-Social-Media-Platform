using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class BlockRepository : IBlockRepository
{
    private readonly InstagramDbContext _context;

    public BlockRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExistsAsync(Guid blockerId, Guid blockedId)
    {
        return _context.Blocks.AnyAsync(b =>
            b.BlockerUserId == blockerId &&
            b.BlockedUserId == blockedId);
    }

    public async Task AddAsync(Block block)
    {
        await _context.Blocks.AddAsync(block);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Guid blockerId, Guid blockedId)
    {
        var block = await _context.Blocks.FirstOrDefaultAsync(b =>
            b.BlockerUserId == blockerId &&
            b.BlockedUserId == blockedId);

        if (block != null)
        {
            _context.Blocks.Remove(block);
            await _context.SaveChangesAsync();
        }
    }

    public Task<List<User>> GetBlockedUsersAsync(Guid blockerId)
    {
        return _context.Users
            .Include(u => u.Profile)
            .Where(u => _context.Blocks.Any(b =>
                b.BlockerUserId == blockerId &&
                b.BlockedUserId == u.Id))
            .ToListAsync();
    }
}