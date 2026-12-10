using Instagram.Application.Features.Users.DTOs;

namespace Instagram.Application.Interfaces.Services;

public interface IBlockService
{
    Task<BlockUserResponseDto> BlockUserAsync(Guid blockerId, Guid blockedId);
    Task UnblockUserAsync(Guid blockerId, Guid blockedId);
    Task<List<BlockUserResponseDto>> GetBlockedUsersAsync(Guid blockerId);
    Task<BlockStatusResponseDto> GetBlockStatusAsync(Guid currentUserId, Guid userId);
}