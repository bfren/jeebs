// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Entities;

/// <summary>
/// TermTaxonomy entity.
/// </summary>
public abstract record class WpTermTaxonomyEntity : WpTermTaxonomyEntityWithId
{
	/// <summary>
	/// TermId.
	/// </summary>
	public Ids.WpTermId TermId { get; init; } = new();

	/// <summary>
	/// Gets the taxonomy.
	/// </summary>
	public Taxonomy Taxonomy { get; init; } = Taxonomy.Blank;

	/// <summary>
	/// Gets the description.
	/// </summary>
	public string Description { get; init; } = string.Empty;

	/// <summary>
	/// ParentId.
	/// </summary>
	public Ids.WpTermId ParentId { get; init; } = new();

	/// <summary>
	/// Gets the count.
	/// </summary>
	public ulong Count { get; init; }
}
