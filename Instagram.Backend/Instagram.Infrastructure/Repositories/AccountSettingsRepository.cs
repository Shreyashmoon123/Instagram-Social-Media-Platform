using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class AccountSettingsRepository : IAccountSettingsRepository
{
    private readonly InstagramDbContext _context;

    public AccountSettingsRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserWithSettingsAsync(Guid userId)
    {
        return await _context.Users
            .Include(u => u.Settings)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}