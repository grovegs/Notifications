---
name: grovegames-notifications
description: Rules for local notifications in game code with GroveGames.Notifications. Use when writing or reviewing code that schedules or cancels a notification, asks for the notification permission, registers a channel, or reacts to the app being opened from a notification.
---

# Using GroveGames.Notifications

Rules for game code that uses this package. They hold in every game. The API is in the package's `README.md`.

- Game code talks to `INotificationScheduler`, `INotificationPermission`, `INotificationChannelRegistry` and `INotificationLaunchSource`, taken through the constructor. Never call a platform notification API.
- Register every channel once at startup, before the first `Schedule`.
- Ask for the permission at a moment the player understands, never on first launch. `Request()` does not block: read `Status` until it leaves `Pending`, then branch on `Granted`, `Denied` and `DeniedPermanently`. Do not ask again after `DeniedPermanently`.
- A notification id is a constant per kind of notification, such as `"stash.full"`. Scheduling the same id again replaces the pending one, so reschedule instead of cancelling first.
- Schedule from the time the player will actually be away: when the app stops being active, with the fire time worked out from game state. Cancel what no longer applies when it is active again.
- Read `ConsumeLaunchPayload()` at startup. It returns the payload only the first time. On iOS it returns `null` until the system has answered, so read it again on a later frame before deciding there was none.
- The payload is a short route such as `"stash"`, never player data.

## Unity

- The models and interfaces are in the `GroveGames.Notifications` namespace. `GroveGames.Notifications.Unity` holds the Android, iOS and Editor implementations.
- Register with `builder.AddNotifications()` in the root installer. It picks the implementations for the current platform; in the Editor they do nothing.
- A notification that is scheduled when the app goes to the background implements `IBackgroundNotification` and is registered with `builder.AddBackgroundNotification<T>()`. The package registers its channel, schedules it when the app stops being active and cancels it when it is active again, so the game does not subscribe to `IApplication.StateChanged` for it.
- A repeating notification on iOS needs a `RepeatInterval` of at least 60 seconds.
- An asmdef that overrides references lists `GroveGames.Notifications.dll` in its precompiled references.
