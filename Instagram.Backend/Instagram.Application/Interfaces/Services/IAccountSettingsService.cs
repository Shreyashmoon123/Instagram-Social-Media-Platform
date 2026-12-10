using Instagram.Application.Features.AccountSettings.DTOs;

namespace Instagram.Application.Interfaces.Services;

public interface IAccountSettingsService
{
    Task<AccountSettingsResponseDto> GetSettingsAsync(Guid userId);

    Task<AccountSettingsResponseDto> UpdatePrivacyAsync(
        Guid userId,
        UpdatePrivacySettingsRequestDto request);

    Task<AccountSettingsResponseDto> UpdateMessageRequestsAsync(
        Guid userId,
        UpdateMessageRequestSettingsDto request);

    Task<AccountSettingsResponseDto> UpdateNotificationsAsync(
        Guid userId,
        UpdateNotificationSettingsDto request);

    Task<AccountSettingsResponseDto> DeactivateAccountAsync(Guid userId);
}