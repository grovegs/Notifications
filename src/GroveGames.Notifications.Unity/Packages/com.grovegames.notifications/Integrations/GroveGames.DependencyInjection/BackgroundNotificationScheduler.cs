using System;
using GroveGames.DependencyInjection;
using UnityEngine;

namespace GroveGames.Notifications.Unity
{
    internal sealed class BackgroundNotificationScheduler<T> : IInitializable, IDisposable where T : IBackgroundNotification
    {
        private readonly T _notification;
        private readonly INotificationScheduler _scheduler;
        private readonly INotificationChannelRegistry _channels;
        private readonly Action<bool> _focusChangedHandler;

        public BackgroundNotificationScheduler(T notification, INotificationScheduler scheduler, INotificationChannelRegistry channels)
        {
            _notification = notification;
            _scheduler = scheduler;
            _channels = channels;
            _focusChangedHandler = HandleFocusChanged;
        }

        public void Initialize()
        {
            _channels.Register(_notification.Channel);
            _scheduler.Cancel(_notification.Id);
            Application.focusChanged += _focusChangedHandler;
        }

        public void Dispose()
        {
            Application.focusChanged -= _focusChangedHandler;
        }

        internal void HandleFocusChanged(bool hasFocus)
        {
            if (hasFocus)
            {
                _scheduler.Cancel(_notification.Id);
                return;
            }

            if (_notification.TryGetRequest(out var request))
            {
                _scheduler.Schedule(request);
            }
        }
    }
}
