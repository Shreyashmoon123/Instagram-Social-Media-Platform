using Instagram.Domain.Entities;

namespace Instagram.Application.Interfaces.Repositories;

public interface IStoryRepository
{
    Task AddAsync(Story story);
    Task<Story?> GetByIdAsync(Guid storyId);
    Task<List<Story>> GetFeedAsync(Guid userId);
    Task<List<Story>> GetUserStoriesAsync(Guid userId);
    Task<bool> HasViewedAsync(Guid storyId, Guid viewerUserId);
    Task AddViewAsync(StoryView storyView);
    Task<List<StoryView>> GetViewersAsync(Guid storyId);
    Task DeleteAsync(Story story);
}