// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.WordPress.Tables;

/// <summary>
/// Term Taxonomy Table.
/// </summary>
public sealed record class TermTaxonomiesTable : Table
{
	/// <summary>
	/// Gets the TermTaxonomyId.
	/// </summary>
	[Id]
	public string Id =>
		"term_taxonomy_id";

	/// <summary>
	/// Gets the TermId.
	/// </summary>
	public string TermId =>
		"term_id";

	/// <summary>
	/// Gets the taxonomy.
	/// </summary>
	public string Taxonomy =>
		"taxonomy";

	/// <summary>
	/// Gets the description.
	/// </summary>
	public string Description =>
		"description";

	/// <summary>
	/// Gets the ParentId.
	/// </summary>
	public string ParentId =>
		"parent";

	/// <summary>
	/// Gets the count.
	/// </summary>
	public string Count =>
		"count";

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="prefix">Table prefix.</param>
	public TermTaxonomiesTable(string prefix) : base($"{prefix}term_taxonomy") { }
}
