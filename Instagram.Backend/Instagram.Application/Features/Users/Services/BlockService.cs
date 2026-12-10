using Instagram.Application.Features.Users.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;

namespace Instagram.Application.Features.Users.Services;

public class BlockService : IBlockService
{
    private readonly IBlockRepository _blockRepository;
    private readonly IUserRepository _userRepository;
    private readonly IFollowRepository _followRepository;

    public BlockService(
        IBlockRepository blockRepository,
        IUserRepository userRepository,
        IFollowRepository followRepository)
    {
        _blockRepository = blockRepository;
        _userRepository = userRepository;
        _followRepository = followRepository;
    }

    public async Task<BlockUserResponseDto> BlockUserAsync(
        Guid blockerId,
        Guid blockedId)
    {
        if (blockerId == blockedId)
            throw new InvalidOperationException("You cannot block yourself.");

        var user = await _userRepository.GetByIdAsync(blockedId);

        if (user == null || !user.IsActive)
            throw new InvalidOperationException("User not found.");

        var alreadyBlocked = await _blockRepository.ExistsAsync(blockerId, blockedId);

        if (alreadyBlocked)
            throw new InvalidOperationException("User is already blocked.");

        await _blockRepository.AddAsync(new Block
        {
            BlockerUserId = blockerId,
            BlockedUserId = blockedId,
            CreatedAt = DateTime.UtcNow
        });

        await _followRepository.RemoveAsync(blockerId, blockedId);
        await _followRepository.RemoveAsync(blockedId, blockerId);

        return new BlockUserResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName,
            FullName = user.Profile?.FullName ?? string.Empty,
            ProfileImageUrl = user.Profile?.ProfileImageUrl,
            BlockedAt = DateTime.UtcNow
        };
    }

    public async Task UnblockUserAsync(Guid blockerId, Guid blockedId)
    {
        var exists = await _blockRepository.ExistsAsync(blockerId, blockedId);

        if (!exists)
            throw new InvalidOperationException("User is not blocked.");

        await _blockRepository.RemoveAsync(blockerId, blockedId);
    }

    public async Task<List<BlockUserResponseDto>> GetBlockedUsersAsync(Guid blockerId)
    {
        var users = await _blockRepository.GetBlockedUsersAsync(blockerId);

        return users.Select(user => new BlockUserResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName,
            FullName = user.Profile?.FullName ?? string.Empty,
            ProfileImageUrl = user.Profile?.ProfileImageUrl,
            BlockedAt = DateTime.UtcNow
        }).ToList();
    }

    public async Task<BlockStatusResponseDto> GetBlockStatusAsync(
        Guid currentUserId,
        Guid userId)
    {
        return new BlockStatusResponseDto
        {
            UserId = userId,
            IsBlockedByMe = await _blockRepository.ExistsAsync(currentUserId, userId),
            IsBlockedByUser = await _blockRepository.ExistsAsync(userId, currentUserId)
        };
    }
}