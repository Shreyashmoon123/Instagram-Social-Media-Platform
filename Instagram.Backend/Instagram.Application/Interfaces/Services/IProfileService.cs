using Instagram.Application.Features.Users.DTOs;

namespace Instagram.Application.Interfaces.Services;

public interface IProfileService
{
    Task<ProfileResponseDto?> GetProfileAsync(Guid userId);
    Task<ProfileResponseDto> UpdateProfileAsync(
        Guid userId,
        UpdateProfileRequestDto request);
    Task<ProfileResponseDto> UpdateProfilePhotoAsync(
        Guid userId,
        UpdateProfilePhotoRequestDto request);
}