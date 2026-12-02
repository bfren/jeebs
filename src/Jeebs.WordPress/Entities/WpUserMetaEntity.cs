// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.WordPress.Entities;

/// <summary>
/// UserMeta entity.
/// </summary>
public abstract record class WpUserMetaEntity : WpUserMetaEntityWithId
{
	/// <summary>
	/// UserId.
	/// </summary>
	public Ids.WpUserId UserId { get; init; } = new();

	/// <summary>
	/// Gets the key.
	/// </summary>
	public string? Key { get; init; }

	/// <summary>
	/// Gets the value.
	/// </summary>
	public string? Value { get; init; }
}
