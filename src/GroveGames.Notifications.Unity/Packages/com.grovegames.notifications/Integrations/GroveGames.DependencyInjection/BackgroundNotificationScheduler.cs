#if GROVEGAMES_PLATFORM
using System;
using GroveGames.DependencyInjection;
using GroveGames.Platform;

namespace GroveGames.Notifications.Unity
{
    internal sealed class BackgroundNotificationScheduler<T> : IInitializable, IDisposable where T : IBackgroundNotification
    {
        private readonly T _notification;
        private readonly IApplication _application;
        private readonly INotificationScheduler _scheduler;
        private readonly INotificationChannelRegistry _channels;
        private readonly Action<ApplicationStateChangedEvent> _stateChangedHandler;

        public BackgroundNotificationScheduler(T notification, IApplication application, INotificationScheduler scheduler, INotificationChannelRegistry channels)
        {
            _notification = notification;
            _application = application;
            _scheduler = scheduler;
            _channels = channels;
            _stateChangedHandler = HandleStateChanged;
        }

        public void Initialize()
        {
            _channels.Register(_notification.Channel);
            _scheduler.Cancel(_notification.Id);
            _application.StateChanged += _stateChangedHandler;
        }

        public void Dispose()
        {
            _application.StateChanged -= _stateChangedHandler;
        }

        private void HandleStateChanged(ApplicationStateChangedEvent change)
        {
            if (change.Current == ApplicationState.Background)
            {
                if (_notification.TryGetRequest(out var request))
                {
                    _scheduler.Schedule(request);
                }

                return;
            }

            if (change.Previous == ApplicationState.Background)
            {
                _scheduler.Cancel(_notification.Id);
            }
        }
    }
}
#endif
