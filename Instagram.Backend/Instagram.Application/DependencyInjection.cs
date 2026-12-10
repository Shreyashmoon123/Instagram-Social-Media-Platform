using Instagram.Application.Features.Authentication.Services;
using Instagram.Application.Features.Comments.Services;
using Instagram.Application.Features.Discovery.Services;
using Instagram.Application.Features.Feed.Services;
using Instagram.Application.Features.Followers.Services;
using Instagram.Application.Features.Likes.Services;
using Instagram.Application.Features.Messaging.Services;
using Instagram.Application.Features.Notifications.Services;
using Instagram.Application.Features.Posts.Services;
using Instagram.Application.Features.Stories.Services;
using Instagram.Application.Features.Users.Services;
using Instagram.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Instagram.Application.Features.AccountSettings.Services;
namespace Instagram.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<ILikeService, LikeService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IFollowService, FollowService>();
        services.AddScoped<IBlockService, BlockService>();
        services.AddScoped<ISavedPostService, SavedPostService>();
        services.AddScoped<IStoryService, StoryService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IHomeFeedService, HomeFeedService>();
        services.AddScoped<IDiscoveryService, DiscoveryService>();
        services.AddScoped<IAccountSettingsService, AccountSettingsService>();

        return services;
    }
}