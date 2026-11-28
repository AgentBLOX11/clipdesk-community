# Calendar JSON format

`schemaVersion` is currently `1`. `channels`, `clips`, `reminders` and `preferences` must be present. An empty calendar is valid.

## Channels

Each channel has a unique stable `id`, a unique `name` (up to 80 characters), a `platform`, an optional `campaign` and optional HTTPS `campaignUrl`. `submissionWindowMinutes` is from 0 to 1440; zero disables the expiry warning. `notifications` controls all reminders linked to this channel.

## Clips

Each clip has a unique stable `id`, a `channelId` referencing a channel, a `title` (up to 180 characters), and `publishAt` in ISO 8601 with explicit UTC offset or `Z`. `videoUrl` and `studioUrl` are optional HTTPS links. `notifications` controls reminders for this clip.

`status` is one of:

| Value | UI label | Notifications |
| --- | --- | --- |
| `draft` | Schiță | No |
| `planned` | Planificat | Yes, if enabled |
| `published` | Publicat | Follow-ups, if enabled |
| `submitted` | Depus | No |

All statuses are user-entered local records. They are not verified with an external platform. The planned submission deadline is calculated from `publishAt`; update that timestamp when the actual publication time differs.

## Personal reminders

A reminder has `id`, `title`, optional `channelId` (empty for General), explicit-offset `due`, optional HTTPS `url`, and `completed`. Completed reminders do not alert. Channel switches also apply to linked personal reminders.

## Preferences

`enabled`, `atPublication`, `after10`, `after25`, `expired` and `startMinimized` are booleans. `beforeMinutes` is 0–60. `timeZoneId` is a Windows timezone ID. First run defaults to the computer's timezone. `extraSound` optionally adds the application's sound to Windows' notification behavior; it defaults to false.

The import operation preserves the target user's preferences. Notification history is separate in `alert-state.json` and is not imported or exported with the calendar.

The app rejects ambiguous or nonexistent local times entered through its date picker during daylight-saving transitions. Explicit-offset dates imported from JSON identify an exact instant and avoid this ambiguity.

Maximum import size: 8 MiB. Maximum counts: 200 channels, 10,000 clips, 10,000 personal reminders. Imports update matching IDs, append new IDs, validate the merged document and leave the live calendar unchanged when validation fails.
