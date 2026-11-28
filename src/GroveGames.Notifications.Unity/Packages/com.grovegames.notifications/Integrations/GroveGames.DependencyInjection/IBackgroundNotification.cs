#if GROVEGAMES_PLATFORM
namespace GroveGames.Notifications.Unity
{
    public interface IBackgroundNotification
    {
        NotificationChannel Channel { get; }
        NotificationId Id { get; }

        bool TryGetRequest(out NotificationRequest request);
    }
}
#endif
