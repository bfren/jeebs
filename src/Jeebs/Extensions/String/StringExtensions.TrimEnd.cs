// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;

namespace Jeebs;

public static partial class StringExtensions
{
	/// <summary>
	/// Trim a string from the end of another string.
	/// </summary>
	/// <param name="this">Input string.</param>
	/// <param name="value">Value to trim.</param>
	/// <returns><paramref name="this"/> with <paramref name="value"/> trimmed from the end.</returns>
	public static string TrimEnd(this string @this, string value) =>
		@this.EndsWith(value, StringComparison.InvariantCulture) switch
		{
			true =>
				@this[..@this.LastIndexOf(value, StringComparison.InvariantCulture)],

			false =>
				@this
		};
}
