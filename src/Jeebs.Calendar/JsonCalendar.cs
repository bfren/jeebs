// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections.Generic;
using Jeebs.Calendar.Functions;
using Jeebs.Calendar.Models;
using Jeebs.Functions;

namespace Jeebs.Calendar;

/// <summary>
/// Export calendar model as JSON.
/// </summary>
public class JsonCalendar : CalendarBase
{
	/// <summary>
	/// Gets the calendar events, keyed by generated event UID. Their times have no time zone.
	/// </summary>
	public Dictionary<string, EventModel> Events { get; internal init; }

	/// <inheritdoc cref="CalendarModel.LastModified"/>
	public DateTime LastModified { get; internal init; }

	/// <inheritdoc cref="CalendarBase.TzId"/>
	public string Timezone { get; internal init; }

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="calendar">Calendar.</param>
	public JsonCalendar(CalendarModel calendar) : this(calendar, DefaultTimezone) { }

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="calendar">Calendar.</param>
	/// <param name="tzid">Timezone.</param>
	public JsonCalendar(CalendarModel calendar, string tzid) : base(calendar, tzid)
	{
		// Set values
		(LastModified, Timezone) = (calendar.LastModified, tzid);

		// Add each event to the dictionary with a unique ID
		Events = [];
		var counter = 0;
		foreach (var e in calendar.Events)
		{
			var uid = CalendarF.GenerateEventUid(counter++, LastModified);

			// Event times are written as they are, but JsonF converts a local time to UTC - #757
			Events.Add(uid, e with
			{
				Start = DateTime.SpecifyKind(e.Start, DateTimeKind.Unspecified),
				End = DateTime.SpecifyKind(e.End, DateTimeKind.Unspecified)
			});
		}
	}

	/// <inheritdoc/>
	public override string ToString() =>
		JsonF.Serialise(new { calendar = this }).UnwrapOrElse(f => /*lang=json,strict*/ $"{{\"calendar\":{{\"error\":\"{f}\"}}}}");
}
