// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Linq;

namespace Jeebs;

/// <summary>
/// DateTime Integer.
/// </summary>
/// <remarks>
/// DateTimes are assumed to be - or converted into - UTC values before being stored.
/// </remarks>
public readonly partial struct DateTimeInt : IEquatable<DateTimeInt>, IParsable<DateTimeInt>
{
	private const string FormatString = "000000000000";

	private static readonly int[] ThirtyDayMonths = [4, 6, 9, 11];

	/// <summary>
	/// Gets the year.
	/// </summary>
	public int Year { get; init; }

	/// <summary>
	/// Gets the month.
	/// </summary>
	public int Month { get; init; }

	/// <summary>
	/// Gets the day.
	/// </summary>
	public int Day { get; init; }

	/// <summary>
	/// Gets the hour.
	/// </summary>
	public int Hour { get; init; }

	/// <summary>
	/// Gets the minute.
	/// </summary>
	public int Minute { get; init; }

	/// <summary>
	/// Construct using zero values.
	/// </summary>
	public DateTimeInt() =>
		(Year, Month, Day, Hour, Minute) = (0, 0, 0, 0, 0);

	/// <summary>
	/// Construct object using specified date/time integers.
	/// </summary>
	/// <param name="year">Year.</param>
	/// <param name="month">Month.</param>
	/// <param name="day">Day.</param>
	/// <param name="hour">Hour.</param>
	/// <param name="minute">Minute.</param>
	public DateTimeInt(int year, int month, int day, int hour, int minute) =>
		(Year, Month, Day, Hour, Minute) = (year, month, day, hour, minute);

	/// <summary>
	/// Construct object using a DateTime object.
	/// </summary>
	/// <param name="dt">DateTime.</param>
	public DateTimeInt(DateTime dt) : this(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute) { }

	/// <summary>
	/// Construct object using a DateTimeOffset object.
	/// </summary>
	/// <param name="dt">DateTimeOffset.</param>
	public DateTimeInt(DateTimeOffset dt) : this(dt.ToUniversalTime().DateTime) { }

	/// <summary>
	/// Construct object from string - must be exactly 12 characters long (yyyymmddHHMM).
	/// </summary>
	/// <param name="value">DateTime string value - format yyyymmddHHMM.</param>
	public DateTimeInt(string? value) =>
		(Year, Month, Day, Hour, Minute) = Parse(value ?? string.Empty, F.DefaultCulture);

	/// <summary>
	/// Construct object from long - will be converted to a 12-digit string with leading zeroes.
	/// </summary>
	/// <param name="value">DateTime long value - format yyyymmddHHMM.</param>
	public DateTimeInt(long value)
	{
		if (value <= 100000000000)
		{
			throw new ArgumentException("Too small - must be 12 digits long", nameof(value));
		}

		if (value > 999912312359) // the maximum allowed value - just before midnight on 31 December 9999
		{
			throw new ArgumentException("Too large - cannot be later than the year 9999", nameof(value));
		}

		(Year, Month, Day, Hour, Minute) = Parse(value.ToString(FormatString, F.DefaultCulture), F.DefaultCulture);
	}

	/// <summary>
	/// Convert to a UTC DateTime - fails if any part is invalid.
	/// </summary>
	public Result<DateTime> ToDateTime() =>
		IsValidDateTime() switch
		{
			{ } x when x.Valid =>
				new DateTime(Year, Month, Day, Hour, Minute, 0, DateTimeKind.Utc),

			{ } x =>
				InvalidPart(x.Part, Year, Month, Day, Hour, Minute)
		};

	/// <summary>
	/// Output object values as correctly formatted string
	/// If the object is not valid, returns a string of zeroes
	/// </summary>
	public override string ToString() =>
		IsValidDateTime().Valid switch
		{
			true =>
				string.Format(F.DefaultCulture, "{0:0000}{1:00}{2:00}{3:00}{4:00}", Year, Month, Day, Hour, Minute),

			false =>
				FormatString
		};

	/// <summary>
	/// Output object values as long
	/// If the object is not valid, returns 0
	/// </summary>
	public long ToLong() =>
		IsValidDateTime().Valid switch
		{
			true when long.TryParse(ToString(), out var value) =>
				value,

			_ =>
				0
		};

	internal (bool Valid, string Part) IsValidDateTime()
	{
		if (Year is < 0 or > 9999)
		{
			return (false, nameof(Year));
		}

		if (Month is < 1 or > 12)
		{
			return (false, nameof(Month));
		}

		if (Day < 1)
		{
			return (false, nameof(Day));
		}

		var daysInMonth = Month switch
		{
			2 =>
				IsLeapYear(Year) ? 29 : 28,

			_ when ThirtyDayMonths.Contains(Month) =>
				30,

			_ =>
				31
		};

		if (Day > daysInMonth)
		{
			return (false, nameof(Day));
		}

		if (Hour is < 0 or > 23)
		{
			return (false, nameof(Hour));
		}

		if (Minute is < 0 or > 59)
		{
			return (false, nameof(Minute));
		}

		return (true, string.Empty);
	}

	internal static bool IsLeapYear(int year)
	{
		if (year % 400 == 0)
		{
			return true;
		}

		if (year % 100 == 0)
		{
			return false;
		}

		return year % 4 == 0;
	}

	#region Static

	/// <summary>
	/// Gets the minimum possible value.
	/// </summary>
	public static DateTimeInt MinValue =>
		new(0, 0, 0, 0, 0);

	/// <summary>
	/// Gets the maximum possible value.
	/// </summary>
	public static DateTimeInt MaxValue =>
		new(9999, 12, 31, 23, 59);

	#endregion Static

	[Failure("Invalid {Part} - 'Y:{Year} M:{Month} D:{Day} H:{Hour} m:{Minute}'.")]
	private static partial Failure InvalidPart(string part, int year, int month, int day, int hour, int minute);
}
