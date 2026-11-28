using GroveGames.DependencyInjection;
#if GROVEGAMES_PLATFORM
using GroveGames.Platform;
#endif
#if GROVEGAMES_DEVELOPERTOOLS
using GroveGames.DeveloperTools.Unity;
using GroveGames.Notifications.Unity.DeveloperTools;
#endif

namespace GroveGames.Notifications.Unity
{
    public static class NotificationsContainerBuilderExtensions
    {
        public static IContainerBuilder AddNotifications(this IContainerBuilder builder)
        {
#if UNITY_EDITOR
            builder.AddSingleton<INotificationScheduler, EditorNotificationScheduler>();
            builder.AddSingleton<INotificationPermission, EditorNotificationPermission>();
            builder.AddSingleton<INotificationChannelRegistry, EditorNotificationChannelRegistry>();
#elif UNITY_ANDROID
            builder.AddSingleton<INotificationScheduler, AndroidNotificationScheduler>();
            builder.AddSingleton<INotificationPermission, AndroidNotificationPermission>();
            builder.AddSingleton<INotificationChannelRegistry, AndroidNotificationChannelRegistry>();
#elif UNITY_IOS
            builder.AddSingleton<INotificationScheduler, IosNotificationScheduler>();
            builder.AddSingleton<INotificationPermission, IosNotificationPermission>();
            builder.AddSingleton<INotificationChannelRegistry, IosNotificationChannelRegistry>();
#else
            builder.AddSingleton<INotificationScheduler, NullNotificationScheduler>();
            builder.AddSingleton<INotificationPermission, NullNotificationPermission>();
            builder.AddSingleton<INotificationChannelRegistry, NullNotificationChannelRegistry>();
#endif
#if GROVEGAMES_DEVELOPERTOOLS
            builder.AddDeveloperOptions<NotificationsDeveloperOptions>();
#endif
            return builder;
        }
#if GROVEGAMES_PLATFORM

        public static IContainerBuilder AddBackgroundNotification<T>(this IContainerBuilder builder) where T : class, IBackgroundNotification
        {
            builder.AddSingleton<T>();
            builder.AddSingleton(resolver => new BackgroundNotificationScheduler<T>(resolver.Resolve<T>(), resolver.Resolve<IApplication>(), resolver.Resolve<INotificationScheduler>(), resolver.Resolve<INotificationChannelRegistry>()));
            return builder;
        }
#endif
    }
}
