using System;
using GroveGames.DependencyInjection;
using GroveGames.Notifications.Testing;
using NUnit.Framework;

namespace GroveGames.Notifications.Unity.Editor.Tests
{
    public sealed class BackgroundNotificationSchedulerTests
    {
        private const string Id = "test.ready";

        private FakeBackgroundNotification _notification = null!;
        private FakeNotificationScheduler _scheduler = null!;
        private FakeNotificationChannelRegistry _channels = null!;
        private BackgroundNotificationScheduler<FakeBackgroundNotification> _backgroundScheduler = null!;

        [SetUp]
        public void SetUp()
        {
            _notification = new FakeBackgroundNotification();
            _scheduler = new FakeNotificationScheduler();
            _channels = new FakeNotificationChannelRegistry();
            _backgroundScheduler = new BackgroundNotificationScheduler<FakeBackgroundNotification>(_notification, _scheduler, _channels);
        }

        [TearDown]
        public void TearDown()
        {
            _backgroundScheduler.Dispose();
        }

        [Test]
        public void Initialize_PendingFromLastSession_RegistersTheChannelAndCancels()
        {
            _scheduler.Schedule(_notification.Request);

            _backgroundScheduler.Initialize();

            Assert.That(_channels.ChannelIds, Is.EqualTo(new[] { "test" }));
            Assert.That(_scheduler.Scheduled, Is.Empty);
        }

        [Test]
        public void FocusChanged_Lost_SchedulesTheRequest()
        {
            _backgroundScheduler.Initialize();

            _backgroundScheduler.HandleFocusChanged(false);

            Assert.That(_scheduler.Scheduled.ContainsKey(Id), Is.True);
        }

        [Test]
        public void FocusChanged_LostWithNothingToSchedule_SchedulesNothing()
        {
            _notification.HasRequest = false;
            _backgroundScheduler.Initialize();

            _backgroundScheduler.HandleFocusChanged(false);

            Assert.That(_scheduler.Scheduled, Is.Empty);
        }

        [Test]
        public void FocusChanged_Regained_Cancels()
        {
            _backgroundScheduler.Initialize();
            _backgroundScheduler.HandleFocusChanged(false);

            _backgroundScheduler.HandleFocusChanged(true);

            Assert.That(_scheduler.Scheduled, Is.Empty);
        }

        [Test]
        public void FocusChanged_LostAgain_ReplacesTheRequest()
        {
            _backgroundScheduler.Initialize();
            _backgroundScheduler.HandleFocusChanged(false);

            _backgroundScheduler.HandleFocusChanged(false);

            Assert.That(_scheduler.Scheduled.Count, Is.EqualTo(1));
        }

        [Test]
        public void AddBackgroundNotification_ContainerInitialized_SchedulesWhenFocusIsLost()
        {
            var builder = new ContainerBuilder();
            builder.AddSingleton<INotificationScheduler>(_scheduler);
            builder.AddSingleton<INotificationChannelRegistry>(_channels);
            builder.AddBackgroundNotification<FakeBackgroundNotification>();
            var container = builder.Build();
            container.InitializeAsync().GetAwaiter().GetResult();

            container.Resolve<BackgroundNotificationScheduler<FakeBackgroundNotification>>().HandleFocusChanged(false);
            var isScheduled = _scheduler.Scheduled.ContainsKey(Id);
            container.Dispose();

            Assert.That(isScheduled, Is.True);
            Assert.That(_channels.ChannelIds, Is.EqualTo(new[] { "test" }));
        }

        public sealed class FakeBackgroundNotification : IBackgroundNotification
        {
            public NotificationChannel Channel => new("test", "Test", "Test channel", NotificationImportance.Default);
            public NotificationId Id => new(BackgroundNotificationSchedulerTests.Id);
            public NotificationRequest Request => new(Id, "Ready", "It is ready", new DateTime(2030, 1, 1), "test");
            public bool HasRequest { get; set; } = true;

            public bool TryGetRequest(out NotificationRequest request)
            {
                request = Request;
                return HasRequest;
            }
        }
    }
}
