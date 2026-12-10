using Instagram.Application.Features.Users.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;

namespace Instagram.Application.Features.Users.Services;

public class ProfileService : IProfileService
{
    private readonly IProfileRepository _profileRepository;

    public ProfileService(IProfileRepository profileRepository)
    {
        _profileRepository = profileRepository;
    }

    public async Task<ProfileResponseDto?> GetProfileAsync(Guid userId)
    {
        var profile = await _profileRepository.GetByUserIdAsync(userId);

        if (profile == null)
            return null;

        return new ProfileResponseDto
        {
            UserId = profile.UserId,
            UserName = profile.User.UserName,
            Email = profile.User.Email,
            FullName = profile.FullName,
            Bio = profile.Bio,
            ProfileImageUrl = profile.ProfileImageUrl,
            Website = profile.Website,
            CreatedAt = profile.User.CreatedAt
        };
    }

    public async Task<ProfileResponseDto> UpdateProfileAsync(
        Guid userId,
        UpdateProfileRequestDto request)
    {
        var profile = await _profileRepository.GetByUserIdAsync(userId);

        if (profile == null)
            throw new KeyNotFoundException("Profile not found.");

        profile.FullName = request.FullName;
        profile.Bio = request.Bio;
        profile.Website = request.Website;

        await _profileRepository.SaveChangesAsync();

        return new ProfileResponseDto
        {
            UserId = profile.UserId,
            UserName = profile.User.UserName,
            Email = profile.User.Email,
            FullName = profile.FullName,
            Bio = profile.Bio,
            ProfileImageUrl = profile.ProfileImageUrl,
            Website = profile.Website,
            CreatedAt = profile.User.CreatedAt
        };
    }

    public async Task<ProfileResponseDto> UpdateProfilePhotoAsync(
        Guid userId,
        UpdateProfilePhotoRequestDto request)
    {
        var profile = await _profileRepository.GetByUserIdAsync(userId);

        if (profile == null)
            throw new KeyNotFoundException("Profile not found.");

        profile.ProfileImageUrl = request.ProfileImageUrl;

        await _profileRepository.SaveChangesAsync();

        return new ProfileResponseDto
        {
            UserId = profile.UserId,
            UserName = profile.User.UserName,
            Email = profile.User.Email,
            FullName = profile.FullName,
            Bio = profile.Bio,
            ProfileImageUrl = profile.ProfileImageUrl,
            Website = profile.Website,
            CreatedAt = profile.User.CreatedAt
        };
    }
}