using Instagram.Application.Features.AccountSettings.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;

namespace Instagram.Application.Features.AccountSettings.Services;

public class AccountSettingsService : IAccountSettingsService
{
    private readonly IAccountSettingsRepository _repository;

    public AccountSettingsService(IAccountSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<AccountSettingsResponseDto> GetSettingsAsync(Guid userId)
    {
        var user = await GetUserAsync(userId);

        return MapToResponse(user);
    }

    public async Task<AccountSettingsResponseDto> UpdatePrivacyAsync(
        Guid userId,
        UpdatePrivacySettingsRequestDto request)
    {
        var user = await GetUserAsync(userId);

        user.Settings!.IsPrivateAccount = request.IsPrivateAccount;

        await _repository.SaveChangesAsync();

        return MapToResponse(user);
    }

    public async Task<AccountSettingsResponseDto> UpdateMessageRequestsAsync(
        Guid userId,
        UpdateMessageRequestSettingsDto request)
    {
        var user = await GetUserAsync(userId);

        user.Settings!.AllowMessageRequests = request.AllowMessageRequests;

        await _repository.SaveChangesAsync();

        return MapToResponse(user);
    }

    public async Task<AccountSettingsResponseDto> UpdateNotificationsAsync(
        Guid userId,
        UpdateNotificationSettingsDto request)
    {
        var user = await GetUserAsync(userId);

        user.Settings!.AllowNotifications = request.AllowNotifications;

        await _repository.SaveChangesAsync();

        return MapToResponse(user);
    }

    public async Task<AccountSettingsResponseDto> DeactivateAccountAsync(Guid userId)
    {
        var user = await GetUserAsync(userId);

        user.IsActive = false;

        await _repository.SaveChangesAsync();

        return MapToResponse(user);
    }

    private async Task<User> GetUserAsync(Guid userId)
    {
        var user = await _repository.GetUserWithSettingsAsync(userId);

        if (user == null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        if (user.Settings == null)
        {
            user.Settings = new UserSettings
            {
                UserId = user.Id,
                User = user,
                IsPrivateAccount = false,
                AllowMessageRequests = true,
                AllowNotifications = true
            };

            await _repository.SaveChangesAsync();
        }

        return user;
    }

    private static AccountSettingsResponseDto MapToResponse(User user)
    {
        return new AccountSettingsResponseDto
        {
            UserId = user.Id,
            IsPrivateAccount = user.Settings!.IsPrivateAccount,
            AllowMessageRequests = user.Settings.AllowMessageRequests,
            AllowNotifications = user.Settings.AllowNotifications,
            IsActive = user.IsActive
        };
    }
}