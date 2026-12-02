// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Data.Enums;

/// <summary>
/// Query JOIN types.
/// </summary>
public enum QueryJoin
{
	/// <summary>
	/// INNER join.
	/// </summary>
	Inner = 0,

	/// <summary>
	/// LEFT join.
	/// </summary>
	Left = 1,

	/// <summary>
	/// RIGHT join.
	/// </summary>
	Right = 2
}
