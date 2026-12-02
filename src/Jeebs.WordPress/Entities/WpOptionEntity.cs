// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.WordPress.Entities;

/// <summary>
/// Option entity.
/// </summary>
public abstract record class WpOptionEntity : WpOptionEntityWithId
{
	/// <summary>
	/// Gets the key.
	/// </summary>
	public string? Key { get; init; }

	/// <summary>
	/// Gets the value.
	/// </summary>
	public string Value { get; init; } = string.Empty;
}
