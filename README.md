# GroveGames.Notifications

Local notifications for mobile games in C#, for Unity and .NET: scheduling, permission, channels and the launch payload.

[![Build Status](https://github.com/grovegs/Notifications/actions/workflows/release.yml/badge.svg)](https://github.com/grovegs/Notifications/actions/workflows/release.yml)
[![Checks](https://github.com/grovegs/Notifications/actions/workflows/checks.yml/badge.svg)](https://github.com/grovegs/Notifications/actions/workflows/checks.yml)
[![NuGet](https://img.shields.io/nuget/v/GroveGames.Notifications)](https://www.nuget.org/packages/GroveGames.Notifications)
[![Latest Release](https://img.shields.io/github/v/release/grovegs/Notifications)](https://github.com/grovegs/Notifications/releases/latest)

## Features

- `INotificationScheduler`: schedule, replace and cancel local notifications
- `INotificationPermission`: read and request the permission to post, without blocking
- `INotificationChannelRegistry`: register the channels a notification is posted to
- `INotificationLaunchSource`: read, once, the payload of the notification that opened the app
- Unity: implementations for Android and iOS on top of `com.unity.mobile.notifications`, and implementations that do nothing for the Editor
- Test doubles for your own tests: `FakeNotificationChannelRegistry`, `FakeNotificationLaunchSource`, `FakeNotificationPermission` and `FakeNotificationScheduler` in the editor-only `GroveGames.Notifications.Unity.Testing` assembly

## .NET

### Installation

```bash
dotnet add package GroveGames.Notifications
```

### Usage

The core holds the models and the four interfaces. An engine package implements them.

```csharp
using GroveGames.Notifications;

channelRegistry.Register(new NotificationChannel("retention", "Reminders", "Come back reminders", NotificationImportance.Default));

if (permission.Status == NotificationPermissionStatus.NotRequested)
{
    permission.Request();
}

scheduler.Schedule(new NotificationRequest(
    new NotificationId("retention.daily"),
    "Your picnic awaits",
    "The ants are back.",
    DateTime.Now.AddHours(24),
    "retention",
    payload: "home"));

var payload = launchSource.ConsumeLaunchPayload();
```

- `Request()` starts the system dialog and returns at once. Read `Status` until it leaves `Pending`.
- Scheduling with an id that is already scheduled replaces that notification.
- `ConsumeLaunchPayload()` returns the payload the first time it is called and `null` after that. On iOS the answer can arrive a few frames after launch: until then it returns `null` without consuming, so call it again on a later frame if it matters.

## Unity

### Installation

1. Install the core package via [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity):
    - Open Window > NuGet > Manage NuGet Packages
    - Search for `GroveGames.Notifications` and install

2. Add the Unity package via Git URL:
    - Open Package Manager (Window > Package Manager)
    - Click "+" > "Add package from git URL"
    - Enter: `https://github.com/grovegs/Notifications.git?path=src/GroveGames.Notifications.Unity/Packages/com.grovegames.notifications`

3. Create a `csc.rsp` file in your `Assets/` directory with the following content to enable C# 10 features:

    ```text
    -langversion:10
    -nullable:enable
    ```

### Usage

With [GroveGames.DependencyInjection](https://github.com/grovegs/DependencyInjection) installed, `AddNotifications()` registers the scheduler, the permission and the channel registry for the current platform. On a platform other than the Editor, Android and iOS it registers `NullNotificationScheduler`, `NullNotificationChannelRegistry` and `NullNotificationPermission`, which schedule nothing and report `DeniedPermanently`, so the same installer works on every platform. It does not register an `INotificationLaunchSource`; when the game reads the notification it was opened from, register `AndroidNotificationLaunchSource`, `IosNotificationLaunchSource` or `EditorNotificationLaunchSource` yourself. Each exists only on its own platform.

```csharp
using GroveGames.Notifications.Unity;

builder.AddNotifications();
```

With [GroveGames.DeveloperTools](https://github.com/grovegs/DeveloperTools) installed and `GROVEGAMES_DEVELOPERTOOLS` defined, `AddNotifications()` also registers the Notifications options: a delay and "Schedule Test", "Request Permission" and "Cancel All" actions. The test uses its own "developer-tools" channel.

`AddBackgroundNotification<T>()` registers a notification that is scheduled when the app loses focus, such as going to the background or showing the app switcher, and cancelled when it gets focus back. `T` implements `IBackgroundNotification`: its channel, its id, and `TryGetRequest`, which builds the request from game state or returns `false` when there is nothing to schedule. At startup the channel is registered and a notification left over from the last session is cancelled, including one already shown in the notification tray on Android.

```csharp
public sealed class EnergyFullNotification : IBackgroundNotification
{
    public NotificationChannel Channel => new("energy", "Energy", "Tells you when energy is full", NotificationImportance.Default);
    public NotificationId Id => new("energy.full");

    public bool TryGetRequest(out NotificationRequest request)
    {
        request = new NotificationRequest(Id, "Energy is full", "Come back and play", DateTime.Now.AddHours(2), "energy");
        return true;
    }
}

builder.AddBackgroundNotification<EnergyFullNotification>();
```

### Platform notes

- Android notification ids come from the text of `NotificationId` through a stable FNV-1a hash. `default(NotificationId)` is the empty id, so give every notification its own id: two requests with the same id replace each other.
- `ChannelId` is a notification channel on Android and the category identifier on iOS. Registering a channel does nothing on iOS.
- A repeating notification on iOS needs a `RepeatInterval` of at least 60 seconds; a shorter one is raised to 60 seconds with a warning. On iOS a repeating notification first fires one interval from now and ignores `FireTime`.
- `FireTime` may be UTC or local; iOS converts a UTC time to local time. A `FireTime` that has already passed fires right away on both platforms.
- A notification that fires while the game is in the foreground is shown on Android and not shown on iOS.
- Cancelling removes the scheduled notification and the delivered one.

## Development

### Project Structure

- `src/GroveGames.Notifications/` - Core .NET library (`net10.0`, `netstandard2.1`)
- `src/GroveGames.Notifications.Unity/` - Unity package
- `tests/` - xUnit tests
- `sandbox/` - Sample applications for testing

### Commands

```bash
dotnet build                        # Build all projects
dotnet format                       # Format code
dotnet test                         # Run tests
dotnet pack -c Release              # Create NuGet packages
```

### Requirements

- .NET 10.0 SDK

## Contributing

Contributions are welcome. Please read the [contribution guide](https://github.com/grovegs/.github/blob/main/CONTRIBUTING.md) first.

## License

Copyright © Grove Games. GroveGames.Notifications is open source under the [MIT license](LICENSE).

[![Grove Games](https://raw.githubusercontent.com/grovegs/.github/main/images/grove-games.svg)](https://grove.gs)
