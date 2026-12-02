// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.WordPress.Entities;

/// <summary>
/// PostMeta entity.
/// </summary>
public abstract record class WpPostMetaEntity : WpPostMetaEntityWithId
{
	/// <summary>
	/// PostId.
	/// </summary>
	public Ids.WpPostId PostId { get; init; } = new();

	/// <summary>
	/// Gets the key.
	/// </summary>
	public string? Key { get; init; }

	/// <summary>
	/// Gets the value.
	/// </summary>
	public string? Value { get; init; }
}
