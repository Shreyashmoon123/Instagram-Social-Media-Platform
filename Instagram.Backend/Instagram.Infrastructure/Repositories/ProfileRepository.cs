using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class ProfileRepository : IProfileRepository
{
    private readonly InstagramDbContext _context;

    public ProfileRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public Task<UserProfile?> GetByUserIdAsync(Guid userId)
    {
        return _context.UserProfiles
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}