using Instagram.Application.Interfaces.Repositories;
using Instagram.Domain.Entities;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Instagram.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly InstagramDbContext _context;

    public UserRepository(InstagramDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        return _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public Task<User?> GetByUserNameAsync(string userName)
    {
        return _context.Users
            .FirstOrDefaultAsync(u => u.UserName == userName);
    }

    public Task<User?> GetByEmailOrUserNameAsync(string value)
    {
        return _context.Users
            .FirstOrDefaultAsync(u =>
                u.Email == value || u.UserName == value);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
    public Task<User?> GetByIdAsync(Guid userId)
{
    return _context.Users
        .Include(u => u.Settings)
        .Include(u => u.Profile)
        .FirstOrDefaultAsync(u => u.Id == userId);
}
}