using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Services;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);

    DateTime GetTokenExpiration();
}