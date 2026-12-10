using Instagram.Application.Features.Stories.DTOs;
using Instagram.Application.Interfaces.Repositories;
using Instagram.Application.Interfaces.Services;
using Instagram.Domain.Entities;

namespace Instagram.Application.Features.Stories.Services;

public class StoryService : IStoryService
{
    private readonly IStoryRepository _storyRepository;

    public StoryService(IStoryRepository storyRepository)
    {
        _storyRepository = storyRepository;
    }

    public async Task<StoryResponseDto> CreateStoryAsync(
        Guid userId,
        CreateStoryRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.MediaUrl))
            throw new InvalidOperationException("Media URL is required.");

        if (string.IsNullOrWhiteSpace(request.MediaType))
            throw new InvalidOperationException("Media type is required.");

        var mediaType = request.MediaType.Trim().ToLowerInvariant();

        if (mediaType != "image" && mediaType != "video")
            throw new InvalidOperationException("Media type must be image or video.");

        var now = DateTime.UtcNow;

        var story = new Story
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            MediaUrl = request.MediaUrl.Trim(),
            MediaType = mediaType,
            CreatedAt = now,
            ExpiresAt = now.AddHours(24)
        };

        await _storyRepository.AddAsync(story);

        var savedStory = await _storyRepository.GetByIdAsync(story.Id);

        return MapStory(savedStory!, userId);
    }

    public async Task<List<StoryResponseDto>> GetFeedAsync(Guid userId)
    {
        var stories = await _storyRepository.GetFeedAsync(userId);

        return stories
            .Select(s => MapStory(s, userId))
            .ToList();
    }

    public async Task<List<StoryResponseDto>> GetUserStoriesAsync(
        Guid currentUserId,
        Guid userId)
    {
        var stories = await _storyRepository.GetUserStoriesAsync(userId);

        return stories
            .Select(s => MapStory(s, currentUserId))
            .ToList();
    }

    public async Task ViewStoryAsync(Guid viewerUserId, Guid storyId)
    {
        var story = await _storyRepository.GetByIdAsync(storyId);

        if (story == null || story.ExpiresAt <= DateTime.UtcNow)
            throw new InvalidOperationException("Story not found or expired.");

        if (story.UserId == viewerUserId)
            return;

        var alreadyViewed = await _storyRepository.HasViewedAsync(
            storyId,
            viewerUserId);

        if (alreadyViewed)
            return;

        var storyView = new StoryView
        {
            StoryId = storyId,
            ViewerUserId = viewerUserId,
            ViewedAt = DateTime.UtcNow
        };

        await _storyRepository.AddViewAsync(storyView);
    }

    public async Task<List<StoryViewResponseDto>> GetViewersAsync(
        Guid currentUserId,
        Guid storyId)
    {
        var story = await _storyRepository.GetByIdAsync(storyId);

        if (story == null)
            throw new InvalidOperationException("Story not found.");

        if (story.UserId != currentUserId)
            throw new InvalidOperationException(
                "You can only view viewers of your own stories.");

        var viewers = await _storyRepository.GetViewersAsync(storyId);

        return viewers.Select(v => new StoryViewResponseDto
        {
            UserId = v.ViewerUserId,
            UserName = v.Viewer.UserName,
            FullName = v.Viewer.Profile?.FullName ?? string.Empty,
            ProfileImageUrl = v.Viewer.Profile?.ProfileImageUrl,
            ViewedAt = v.ViewedAt
        }).ToList();
    }

    public async Task DeleteStoryAsync(Guid userId, Guid storyId)
    {
        var story = await _storyRepository.GetByIdAsync(storyId);

        if (story == null)
            throw new InvalidOperationException("Story not found.");

        if (story.UserId != userId)
            throw new InvalidOperationException(
                "You can only delete your own stories.");

        await _storyRepository.DeleteAsync(story);
    }

    private static StoryResponseDto MapStory(
        Story story,
        Guid currentUserId)
    {
        return new StoryResponseDto
        {
            Id = story.Id,
            UserId = story.UserId,
            UserName = story.User.UserName,
            FullName = story.User.Profile?.FullName ?? string.Empty,
            ProfileImageUrl = story.User.Profile?.ProfileImageUrl,
            MediaUrl = story.MediaUrl,
            MediaType = story.MediaType,
            CreatedAt = story.CreatedAt,
            ExpiresAt = story.ExpiresAt,
            ViewsCount = story.Views.Count,
            IsViewedByCurrentUser = story.Views.Any(v =>
                v.ViewerUserId == currentUserId)
        };
    }
}