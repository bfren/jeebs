// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Functions;

public static partial class UriF
{
	/// <summary>
	/// Returns true if <paramref name="input"/> is a valid HTTPS URI.
	/// </summary>
	/// <param name="input">Input URI.</param>
	/// <returns>Whether or not <paramref name="input"/> is a valid HTTPS URI.</returns>
	public static bool IsHttps(string input) =>
		IsHttp(input, true);
}
