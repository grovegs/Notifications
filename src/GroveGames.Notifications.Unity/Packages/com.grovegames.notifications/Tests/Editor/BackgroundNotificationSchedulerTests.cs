using System;
using GroveGames.DependencyInjection;
using GroveGames.Notifications.Testing;
using GroveGames.Platform;
using GroveGames.Platform.Testing;
using NUnit.Framework;

namespace GroveGames.Notifications.Unity.Editor.Tests
{
    public sealed class BackgroundNotificationSchedulerTests
    {
        private const string Id = "test.ready";

        private FakeBackgroundNotification _notification = null!;
        private FakeApplication _application = null!;
        private FakeNotificationScheduler _scheduler = null!;
        private FakeNotificationChannelRegistry _channels = null!;
        private BackgroundNotificationScheduler<FakeBackgroundNotification> _backgroundScheduler = null!;

        [SetUp]
        public void SetUp()
        {
            _notification = new FakeBackgroundNotification();
            _application = new FakeApplication();
            _scheduler = new FakeNotificationScheduler();
            _channels = new FakeNotificationChannelRegistry();
            _backgroundScheduler = new BackgroundNotificationScheduler<FakeBackgroundNotification>(_notification, _application, _scheduler, _channels);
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
        public void StateChanged_ToBackground_SchedulesTheRequest()
        {
            _backgroundScheduler.Initialize();

            _application.SetState(ApplicationState.Background);

            Assert.That(_scheduler.Scheduled.ContainsKey(Id), Is.True);
        }

        [Test]
        public void StateChanged_ToBackgroundWithNothingToSchedule_SchedulesNothing()
        {
            _notification.HasRequest = false;
            _backgroundScheduler.Initialize();

            _application.SetState(ApplicationState.Background);

            Assert.That(_scheduler.Scheduled, Is.Empty);
        }

        [Test]
        public void StateChanged_BackFromBackground_Cancels()
        {
            _backgroundScheduler.Initialize();
            _application.SetState(ApplicationState.Background);

            _application.SetState(ApplicationState.Active);

            Assert.That(_scheduler.Scheduled, Is.Empty);
        }

        [Test]
        public void StateChanged_BackFromBackgroundToInactive_KeepsTheRequest()
        {
            _backgroundScheduler.Initialize();
            _application.SetState(ApplicationState.Background);

            _application.SetState(ApplicationState.Inactive);

            Assert.That(_scheduler.Scheduled.ContainsKey(Id), Is.True);
        }

        [Test]
        public void StateChanged_BackToActiveThroughInactive_Cancels()
        {
            _backgroundScheduler.Initialize();
            _application.SetState(ApplicationState.Background);
            _application.SetState(ApplicationState.Inactive);

            _application.SetState(ApplicationState.Active);

            Assert.That(_scheduler.Scheduled, Is.Empty);
        }

        [Test]
        public void AddBackgroundNotification_ContainerInitialized_SchedulesOnBackgroundUntilDisposed()
        {
            var builder = new ContainerBuilder();
            builder.AddSingleton<IApplication>(_application);
            builder.AddSingleton<INotificationScheduler>(_scheduler);
            builder.AddSingleton<INotificationChannelRegistry>(_channels);
            builder.AddBackgroundNotification<FakeBackgroundNotification>();
            var container = builder.Build();
            container.InitializeAsync().GetAwaiter().GetResult();

            _application.SetState(ApplicationState.Background);
            var isScheduled = _scheduler.Scheduled.ContainsKey(Id);
            _application.SetState(ApplicationState.Active);
            container.Dispose();
            _application.SetState(ApplicationState.Background);

            Assert.That(isScheduled, Is.True);
            Assert.That(_channels.ChannelIds, Is.EqualTo(new[] { "test" }));
            Assert.That(_scheduler.Scheduled, Is.Empty);
        }

        [Test]
        public void StateChanged_ToInactive_SchedulesTheRequest()
        {
            _backgroundScheduler.Initialize();

            _application.SetState(ApplicationState.Inactive);

            Assert.That(_scheduler.Scheduled.ContainsKey(Id), Is.True);
        }

        [Test]
        public void StateChanged_InactiveToBackground_SchedulesOnce()
        {
            _backgroundScheduler.Initialize();
            _application.SetState(ApplicationState.Inactive);
            _scheduler.CancelAll();

            _application.SetState(ApplicationState.Background);

            Assert.That(_scheduler.Scheduled, Is.Empty);
        }

        [Test]
        public void StateChanged_AfterDispose_SchedulesNothing()
        {
            _backgroundScheduler.Initialize();
            _backgroundScheduler.Dispose();

            _application.SetState(ApplicationState.Background);

            Assert.That(_scheduler.Scheduled, Is.Empty);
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
