// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.WordPress.Tables;

/// <summary>
/// Term Table.
/// </summary>
public sealed record class TermsTable : Table
{
	/// <summary>
	/// Gets the TermId.
	/// </summary>
	[Id]
	public string Id =>
		"term_id";

	/// <summary>
	/// Gets the title.
	/// </summary>
	public string Title =>
		"name";

	/// <summary>
	/// Gets the slug.
	/// </summary>
	public string Slug =>
		"slug";

	/// <summary>
	/// Gets the group.
	/// </summary>
	public string Group =>
		"term_group";

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="prefix">Table prefix.</param>
	public TermsTable(string prefix) : base($"{prefix}terms") { }
}
