
using Instagram.Application.Features.Authentication.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Instagram.Application.Features.Authentication.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly PasswordHasher<User> _passwordHasher;

    public AuthService(
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _passwordHasher = new PasswordHasher<User>();
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var existingEmail = await _userRepository.GetByEmailAsync(request.Email);

        if (existingEmail != null)
            throw new InvalidOperationException("Email is already registered.");

        var existingUserName = await _userRepository.GetByUserNameAsync(request.UserName);

        if (existingUserName != null)
            throw new InvalidOperationException("Username is already taken.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = request.UserName,
            Email = request.Email,
            IsEmailVerified = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        user.Profile = new UserProfile
        {
            UserId = user.Id,
            FullName = request.FullName,
            User = user
        };

        user.Settings = new UserSettings
        {
            UserId = user.Id,
            IsPrivateAccount = false,
            AllowMessageRequests = true,
            AllowNotifications = true,
            User = user
        };

        await _userRepository.AddAsync(user);

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userRepository.GetByEmailOrUserNameAsync(
            request.EmailOrUserName);

        if (user == null || !user.IsActive)
            throw new UnauthorizedAccessException("Invalid email/username or password.");

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Invalid email/username or password.");

        return CreateAuthResponse(user);
    }

    private AuthResponseDto CreateAuthResponse(User user)
    {
        var token = _jwtTokenGenerator.GenerateToken(user);
        var expiration = _jwtTokenGenerator.GetTokenExpiration();

        return new AuthResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            AccessToken = token,
            ExpiresAt = expiration
        };
    }
}
