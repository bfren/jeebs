// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;

namespace Jeebs.Constants;

/// <summary>
/// Unpluralisable words.
/// </summary>
public static class UnPluralisables
{
	/// <summary>
	/// Return all unpluralisable words.
	/// </summary>
	public static List<string> All =>
		[
			"aircraft",
			"deer",
			"equipment",
			"fish",
			"information",
			"money",
			"rice",
			"series",
			"sheep",
			"species",
			"swine",
			"trout",
		];
}
