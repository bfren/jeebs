// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Text;
using Jeebs.Calendar.Functions;
using Jeebs.Calendar.Models;

namespace Jeebs.Calendar;

/// <summary>
/// Export calendar model as VCalendar (ICS format).
/// </summary>
/// <param name="calendar">Calendar.</param>
/// <param name="tzid">Timezone.</param>
public class VCalendar(CalendarModel calendar, string tzid) : CalendarBase(calendar, tzid)
{
	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="calendar">Calendar.</param>
	public VCalendar(CalendarModel calendar) : this(calendar, DefaultTimezone) { }

	/// <summary>
	/// Convert calendar to ICS format.
	/// </summary>
	/// <param name="domain">Calendar / app domain.</param>
	public string ToString(string domain)
	{
		// Add Header
		var builder = new StringBuilder();
		_ = builder.Append(GetHeader());

		// Add Timezone
		_ = builder.Append(GetTimezone());

		// Add Events
		var counter = 0;
		foreach (var e in Calendar.Events)
		{
			var uid = CalendarF.GenerateEventUid(counter++, Calendar.LastModified, domain);
			_ = builder.Append(GetEvent(Calendar.LastModified, TzId, uid, e));
		}

		// Add Footer
		_ = builder.Append(GetFooter());

		// Return VCalendar string
		return builder.ToString();
	}

	/// <summary>
	/// Get Header.
	/// </summary>
	/// <returns>Header string.</returns>
	internal static string GetHeader()
	{
		var builder = new StringBuilder();
		builder.AppendMax75("BEGIN:VCALENDAR");
		builder.AppendMax75("VERSION:2.0");
		builder.AppendMax75("PRODID:-//bfren//NONSGML Jeebs.Calendar//EN");
		builder.AppendMax75("CALSCALE:GREGORIAN");
		builder.AppendMax75("X-PUBLISHED-TTL:PT1H");
		return builder.ToString();
	}

	/// <summary>
	/// Get the Europe/London timezone (GMT / BST).
	/// </summary>
	/// <returns>Timezone string.</returns>
	internal static string GetTimezoneGmt()
	{
		var builder = new StringBuilder();
		builder.AppendMax75("BEGIN:VTIMEZONE");
		builder.AppendMax75("TZID:Europe/London");
		builder.AppendMax75("BEGIN:STANDARD");
		builder.AppendMax75("TZNAME:GMT");
		builder.AppendMax75("DTSTART:19710101T020000");
		builder.AppendMax75("TZOFFSETFROM:+0100");
		builder.AppendMax75("TZOFFSETTO:+0000");
		builder.AppendMax75("RRULE:FREQ=YEARLY;BYMONTH=10;BYDAY=-1SU");
		builder.AppendMax75("END:STANDARD");
		builder.AppendMax75("BEGIN:DAYLIGHT");
		builder.AppendMax75("TZNAME:BST");
		builder.AppendMax75("DTSTART:19710101T010000");
		builder.AppendMax75("TZOFFSETFROM:+0000");
		builder.AppendMax75("TZOFFSETTO:+0100");
		builder.AppendMax75("RRULE:FREQ=YEARLY;BYMONTH=3;BYDAY=-1SU");
		builder.AppendMax75("END:DAYLIGHT");
		builder.AppendMax75("END:VTIMEZONE");
		return builder.ToString();
	}

	/// <summary>
	/// Get Event.
	/// </summary>
	/// <param name="lastModified">Calendar last modified date - treated as UTC if it has no time zone.</param>
	/// <param name="tzid">Timezone ID.</param>
	/// <param name="uid">Event ID.</param>
	/// <param name="e">Event model.</param>
	/// <returns>Event string.</returns>
	internal static string GetEvent(DateTime lastModified, string tzid, string uid, EventModel e)
	{
		// RFC 5545 requires these timestamps to be in UTC, marked by a Z. ToUniversalTime treats a date with no time
		// zone, such as one from MySQL, as server local time, so only convert a local one - #757
		var utc = lastModified.Kind == DateTimeKind.Local ? lastModified.ToUniversalTime() : lastModified;
		var timestamp = $"{Format(utc)}Z";

		var builder = new StringBuilder();
		builder.AppendMax75("BEGIN:VEVENT");
		builder.AppendMax75($"UID:{uid}");
		builder.AppendMax75($"CREATED:{timestamp}");
		builder.AppendMax75($"LAST-MODIFIED:{timestamp}");
		builder.AppendMax75($"DTSTAMP:{timestamp}");
		builder.AppendMax75($"SUMMARY:{Escape(e.Summary)}");
		builder.AppendMax75($"DESCRIPTION:{Escape(e.Description)}");
		builder.AppendMax75($"LOCATION:{Escape(e.Location)}");

		if (e.IsAllDay)
		{
			// A date with no time can't have a time zone, and DTEND is the day after the last day (RFC 5545) - #745
			// End used to be ignored here, so it may not be set: DTEND must be after DTSTART
			var lastDay = e.End > e.Start ? e.End : e.Start;
			builder.AppendMax75($"DTSTART;VALUE=DATE:{Format(e.Start, false)}");
			builder.AppendMax75($"DTEND;VALUE=DATE:{Format(lastDay.AddDays(1), false)}");
		}
		else
		{
			builder.AppendMax75($"DTSTART;TZID={tzid}:{Format(e.Start)}");
			builder.AppendMax75($"DTEND;TZID={tzid}:{Format(e.End)}");
		}

		if (e.Free)
		{
			builder.AppendMax75("TRANSP:TRANSPARENT");
		}

		builder.AppendMax75("END:VEVENT");
		return builder.ToString();
	}

	/// <summary>
	/// Get Footer.
	/// </summary>
	/// <returns>Footer string.</returns>
	internal static string GetFooter()
	{
		var builder = new StringBuilder();
		builder.AppendMax75("END:VCALENDAR");
		return builder.ToString();
	}

	/// <summary>
	/// Format date with or without the time.
	/// </summary>
	/// <param name="dt">Date Time.</param>
	/// <param name="withTime">If true will include the time.</param>
	/// <returns>DateTime string.</returns>
	internal static string Format(DateTime dt, bool withTime = true) =>
		dt.ToString(withTime ? @"yyyyMMdd\THHmmss" : "yyyyMMdd", F.DisplayCulture);

	/// <summary>
	/// Escape a TEXT value according to
	/// https://icalendar.org/iCalendar-RFC-5545/3-3-11-text.html.
	/// </summary>
	/// <param name="text">Text value (null - e.g. from a database row - is treated as empty).</param>
	/// <returns>Escaped text.</returns>
	internal static string Escape(string? text) =>
		(text ?? string.Empty)
			.Replace(@"\", @"\\", StringComparison.Ordinal)
			.Replace(";", @"\;", StringComparison.Ordinal)
			.Replace(",", @"\,", StringComparison.Ordinal)
			.ReplaceLineEndings(@"\n");

	/// <summary>
	/// Get Timezone information.
	/// </summary>
	/// <returns>TimeZone string.</returns>
	public virtual string GetTimezone() =>
		GetTimezoneGmt();
}
