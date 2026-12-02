// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.WordPress.Entities;

/// <summary>
/// Term entity.
/// </summary>
public abstract record class WpTermEntity : WpTermEntityWithId
{
	/// <summary>
	/// Gets the title.
	/// </summary>
	public string Title { get; init; } = string.Empty;

	/// <summary>
	/// Gets the slug.
	/// </summary>
	public string Slug { get; init; } = string.Empty;

	/// <summary>
	/// Gets the group.
	/// </summary>
	public ulong Group { get; init; }
}
