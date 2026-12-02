// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.WordPress.Tables;

/// <summary>
/// User Meta Table.
/// </summary>
public sealed record class UsersMetaTable : Table
{
	/// <summary>
	/// Gets the UserMetaId.
	/// </summary>
	[Id]
	public string Id =>
		"umeta_id";

	/// <summary>
	/// Gets the UserId.
	/// </summary>
	public string UserId =>
		"user_id";

	/// <summary>
	/// Gets the key.
	/// </summary>
	public string Key =>
		"meta_key";

	/// <summary>
	/// Gets the value.
	/// </summary>
	public string Value =>
		"meta_value";

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="prefix">Table prefix.</param>
	public UsersMetaTable(string prefix) : base($"{prefix}usermeta") { }
}
