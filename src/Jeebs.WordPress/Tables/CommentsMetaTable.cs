// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.WordPress.Tables;

/// <summary>
/// Comment Meta Table.
/// </summary>
public sealed record class CommentsMetaTable : Table
{
	/// <summary>
	/// Gets the CommentMetaId.
	/// </summary>
	[Id]
	public string Id =>
		"meta_id";

	/// <summary>
	/// Gets the CommentId.
	/// </summary>
	public string CommentId =>
		"comment_id";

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
	/// <param name="prefix">Table Prefix.</param>
	public CommentsMetaTable(string prefix) : base($"{prefix}commentmeta") { }
}
