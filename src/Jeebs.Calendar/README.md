# Jeebs.Calendar

Turns a list of events into an iCalendar (`.ics`) feed that calendar apps can subscribe to, or into JSON.

## Install

```bash
dotnet add package Jeebs.Calendar --prerelease
```

## Usage

```csharp
using Jeebs.Calendar;
using Jeebs.Calendar.Models;
using Jeebs.Functions;

var events = ListF.Create(
	new EventModel(
		Start: new DateTime(2027, 1, 4, 10, 0, 0),
		End: new DateTime(2027, 1, 4, 11, 0, 0),
		IsAllDay: false,
		Summary: "Team meeting",
		Description: "Plans for the new year.",
		Location: "Room 1",
		Free: false
	)
);

var calendar = new CalendarModel(events, LastModified: DateTime.UtcNow);

// The domain makes each event's ID unique
var ics = new VCalendar(calendar).ToString("example.com");
var json = new JsonCalendar(calendar).ToString();
```

For an all-day event, set `IsAllDay` to `true` and `End` to the last day, so an event on one day has the same `Start` and `End`.

Set `Free` to `true` for an event that shouldn't show the person as busy.

## Time zones

`LastModified` is written in UTC. A date with no time zone is treated as UTC, and a local one is converted.

Event times are written as they are, not converted. The time zone is `Europe/London` unless you pass another to the constructor.

To use another one with `VCalendar`, inherit from it and override `GetTimezone()` too, because the built-in definition is only for `Europe/London`.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Calendar)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
