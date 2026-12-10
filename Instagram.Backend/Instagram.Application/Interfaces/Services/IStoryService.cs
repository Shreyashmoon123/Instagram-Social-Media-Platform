using Instagram.Application.Features.Stories.DTOs;

namespace Instagram.Application.Interfaces.Services;

public interface IStoryService
{
    Task<StoryResponseDto> CreateStoryAsync(
        Guid userId,
        CreateStoryRequestDto request);

    Task<List<StoryResponseDto>> GetFeedAsync(Guid userId);

    Task<List<StoryResponseDto>> GetUserStoriesAsync(
        Guid currentUserId,
        Guid userId);

    Task ViewStoryAsync(Guid viewerUserId, Guid storyId);

    Task<List<StoryViewResponseDto>> GetViewersAsync(
        Guid currentUserId,
        Guid storyId);

    Task DeleteStoryAsync(Guid userId, Guid storyId);
}