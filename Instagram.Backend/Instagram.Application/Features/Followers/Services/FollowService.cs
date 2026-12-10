using Instagram.Application.Features.Followers.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;
using Instagram.Domain.Enums;

namespace Instagram.Application.Features.Followers.Services;

public class FollowService : IFollowService
{
    private readonly IFollowRepository _followRepository;
    private readonly IFollowRequestRepository _followRequestRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;

    public FollowService(
        IFollowRepository followRepository,
        IFollowRequestRepository followRequestRepository,
        IUserRepository userRepository,
        INotificationService notificationService)
    {
        _followRepository = followRepository;
        _followRequestRepository = followRequestRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
    }

    public async Task<string> FollowUserAsync(
        Guid currentUserId,
        Guid userId)
    {
        if (currentUserId == userId)
            throw new InvalidOperationException("You cannot follow yourself.");

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null || !user.IsActive)
            throw new InvalidOperationException("User not found.");

        if (await _followRepository.ExistsAsync(currentUserId, userId))
            throw new InvalidOperationException("Already following this user.");

        if (await _followRequestRepository.GetPendingRequestAsync(
            currentUserId, userId) != null)
            throw new InvalidOperationException("Follow request already sent.");

        if (user.Settings?.IsPrivateAccount == true)
        {
            var request = new FollowRequest
            {
                Id = Guid.NewGuid(),
                RequesterUserId = currentUserId,
                TargetUserId = userId,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await _followRequestRepository.AddAsync(request);

            await _notificationService.CreateAsync(
                userId,
                currentUserId,
                NotificationType.FollowRequest);

            return "Follow request sent successfully.";
        }

        var follow = new Follow
        {
            FollowerUserId = currentUserId,
            FollowedUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _followRepository.AddAsync(follow);

        await _notificationService.CreateAsync(
            userId,
            currentUserId,
            NotificationType.Follow);

        return "User followed successfully.";
    }

    public async Task UnfollowUserAsync(Guid currentUserId, Guid userId)
    {
        await _followRepository.RemoveAsync(currentUserId, userId);
    }

    public async Task<List<FollowUserResponseDto>> GetFollowersAsync(Guid userId)
    {
        var users = await _followRepository.GetFollowersAsync(userId);

        return users.Select(user => new FollowUserResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName,
            FullName = user.Profile?.FullName ?? string.Empty,
            ProfileImageUrl = user.Profile?.ProfileImageUrl,
            IsFollowing = true
        }).ToList();
    }

    public async Task<List<FollowUserResponseDto>> GetFollowingAsync(Guid userId)
    {
        var users = await _followRepository.GetFollowingAsync(userId);

        return users.Select(user => new FollowUserResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName,
            FullName = user.Profile?.FullName ?? string.Empty,
            ProfileImageUrl = user.Profile?.ProfileImageUrl,
            IsFollowing = true
        }).ToList();
    }

    public async Task<List<FollowRequestResponseDto>> GetPendingRequestsAsync(
        Guid userId)
    {
        var requests = await _followRequestRepository.GetPendingRequestsAsync(userId);

        return requests.Select(request => new FollowRequestResponseDto
        {
            Id = request.Id,
            RequesterUserId = request.RequesterUserId,
            RequesterUserName = request.Requester.UserName,
            CreatedAt = request.CreatedAt,
            Status = request.Status
        }).ToList();
    }

    public async Task AcceptRequestAsync(Guid userId, Guid requestId)
    {
        var request = await _followRequestRepository.GetByIdAsync(requestId);

        if (request == null ||
            request.TargetUserId != userId ||
            request.Status != "Pending")
            throw new InvalidOperationException("Invalid follow request.");

        var follow = new Follow
        {
            FollowerUserId = request.RequesterUserId,
            FollowedUserId = request.TargetUserId,
            CreatedAt = DateTime.UtcNow
        };

        await _followRepository.AddAsync(follow);

        request.Status = "Accepted";
        request.RespondedAt = DateTime.UtcNow;

        await _followRequestRepository.SaveChangesAsync();

        await _notificationService.CreateAsync(
            request.RequesterUserId,
            userId,
            NotificationType.FollowRequestAccepted);
    }

    public async Task RejectRequestAsync(Guid userId, Guid requestId)
    {
        var request = await _followRequestRepository.GetByIdAsync(requestId);

        if (request == null ||
            request.TargetUserId != userId ||
            request.Status != "Pending")
            throw new InvalidOperationException("Invalid follow request.");

        request.Status = "Rejected";
        request.RespondedAt = DateTime.UtcNow;

        await _followRequestRepository.SaveChangesAsync();
    }
}