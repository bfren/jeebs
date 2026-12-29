// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;

namespace Jeebs;

public static partial class DateTimeExtensions
{
	/// <summary>
	/// Return a sortable format date/time value (yyyy-MM-dd HH:mm:ss.ffff), converted to UTC only if it is
	/// <see cref="DateTimeKind.Local"/>.
	/// </summary>
	/// <param name="this">DateTime object.</param>
	/// <returns>Sortable DateTime string.</returns>
	public static string ToSortableString(this DateTime @this) =>
		// ToUniversalTime treats a date with no time zone, such as one from MySQL, as server local time - #773
		(@this.Kind == DateTimeKind.Local ? @this.ToUniversalTime() : @this)
			.ToString("yyyy-MM-dd HH:mm:ss.ffff", F.DisplayCulture);
}
