// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Text.Json;

namespace Jeebs.Functions;

public static partial class JsonF
{
	/// <summary>
	/// Get a copy of <see cref="Options"/>, which can be changed without affecting the original.
	/// </summary>
	/// <returns>Copy of <see cref="Options"/>, including the converters.</returns>
	public static JsonSerializerOptions CopyOptions() =>
		new(Options);
}
