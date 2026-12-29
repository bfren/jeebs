// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Text;
using Jeebs.Calendar.Models;

namespace Jeebs.Calendar.VCalendar_Tests;

public class GetEvent_Tests
{
	[Fact]
	public void Returns_Correct_Event_Definition()
	{
		// Arrange
		var lastModified = Rnd.DateTime;
		var tzid = Rnd.Str;
		var uid = Rnd.Str;
		var e = new EventModel(Rnd.DateTime, Rnd.DateTime, false, Rnd.Str, Rnd.Str, Rnd.Str, false);
		var expected = new StringBuilder()
			.AppendLine("BEGIN:VEVENT")
			.AppendLine($"UID:{uid}")
			.AppendLine($"CREATED:{VCalendar.Format(lastModified)}Z")
			.AppendLine($"LAST-MODIFIED:{VCalendar.Format(lastModified)}Z")
			.AppendLine($"DTSTAMP:{VCalendar.Format(lastModified)}Z")
			.AppendLine($"SUMMARY:{e.Summary}")
			.AppendLine($"DESCRIPTION:{e.Description}")
			.AppendLine($"LOCATION:{e.Location}")
			.AppendLine($"DTSTART;TZID={tzid}:{VCalendar.Format(e.Start)}")
			.AppendLine($"DTEND;TZID={tzid}:{VCalendar.Format(e.End)}")
			.AppendLine("END:VEVENT")
			.ToString()
			.ReplaceLineEndings("\r\n");

		// Act
		var result = VCalendar.GetEvent(lastModified, tzid, uid, e);

		// Assert
		Assert.Equal(expected, result);
	}

	// RFC 5545 doesn't allow a time zone on a date with no time, and DTEND is the day after the last day - #745
	[Theory]
	[InlineData(1, "20270131")]
	[InlineData(3, "20270202")]
	public void Returns_Correct_AllDay_Event_Definition(int days, string expectedEnd)
	{
		// Arrange
		var lastModified = Rnd.DateTime;
		var tzid = Rnd.Str;
		var uid = Rnd.Str;
		var start = new DateTime(2027, 1, 30);
		var e = new EventModel(start, start.AddDays(days - 1), true, Rnd.Str, Rnd.Str, Rnd.Str, true);
		var expected = new StringBuilder()
			.AppendLine("BEGIN:VEVENT")
			.AppendLine($"UID:{uid}")
			.AppendLine($"CREATED:{VCalendar.Format(lastModified)}Z")
			.AppendLine($"LAST-MODIFIED:{VCalendar.Format(lastModified)}Z")
			.AppendLine($"DTSTAMP:{VCalendar.Format(lastModified)}Z")
			.AppendLine($"SUMMARY:{e.Summary}")
			.AppendLine($"DESCRIPTION:{e.Description}")
			.AppendLine($"LOCATION:{e.Location}")
			.AppendLine("DTSTART;VALUE=DATE:20270130")
			.AppendLine($"DTEND;VALUE=DATE:{expectedEnd}")
			.AppendLine("TRANSP:TRANSPARENT")
			.AppendLine("END:VEVENT")
			.ToString()
			.ReplaceLineEndings("\r\n");

		// Act
		var result = VCalendar.GetEvent(lastModified, tzid, uid, e);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void AllDay_Event_With_End_Before_Start__Lasts_One_Day()
	{
		// Arrange
		var e = new EventModel(new(2027, 1, 30), default, true, Rnd.Str, Rnd.Str, Rnd.Str, false);

		// Act
		var result = VCalendar.GetEvent(Rnd.DateTime, Rnd.Str, Rnd.Str, e);

		// Assert
		Assert.Contains("\r\nDTSTART;VALUE=DATE:20270130\r\nDTEND;VALUE=DATE:20270131\r\n", result);
	}

	// RFC 5545 requires these three to be in UTC. The date is in summer, so on a computer set to UK time this fails if
	// a date with no time zone is treated as local, or a local one isn't converted - #757
	[Theory]
	[InlineData(DateTimeKind.Unspecified)]
	[InlineData(DateTimeKind.Utc)]
	[InlineData(DateTimeKind.Local)]
	public void Writes_LastModified_As_Utc(DateTimeKind kind)
	{
		// Arrange
		var utc = new DateTime(2026, 6, 1, 0, 30, 0, DateTimeKind.Utc);
		var lastModified = kind == DateTimeKind.Local ? utc.ToLocalTime() : DateTime.SpecifyKind(utc, kind);
		var e = new EventModel(Rnd.DateTime, Rnd.DateTime, false, Rnd.Str, Rnd.Str, Rnd.Str, false);

		// Act
		var result = VCalendar.GetEvent(lastModified, Rnd.Str, Rnd.Str, e);

		// Assert
		Assert.Contains(
			"\r\nCREATED:20260601T003000Z\r\nLAST-MODIFIED:20260601T003000Z\r\nDTSTAMP:20260601T003000Z\r\n",
			result
		);
	}

	[Fact]
	public void Escapes_Description_And_Location()
	{
		// Arrange
		var e = new EventModel(Rnd.DateTime, Rnd.DateTime, false, Rnd.Str, "line one\nline two", "Room 1, Building 2", false);

		// Act
		var result = VCalendar.GetEvent(Rnd.DateTime, Rnd.Str, Rnd.Str, e);

		// Assert
		Assert.Contains("\r\nDESCRIPTION:line one\\nline two\r\n", result);
		Assert.Contains("\r\nLOCATION:Room 1\\, Building 2\r\n", result);
	}
}
