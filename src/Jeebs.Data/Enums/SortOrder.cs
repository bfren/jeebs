// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Data.Enums;

/// <summary>
/// Sort order.
/// </summary>
public enum SortOrder
{
	/// <summary>
	/// Ascending order.
	/// </summary>
	Ascending = 1 << 0,

	/// <summary>
	/// Descending order.
	/// </summary>
	Descending = 1 << 1
}
