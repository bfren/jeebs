// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;
using Jeebs.Data.Query;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Query.Options;

/// <summary>
/// Query Posts Taxonomy Options.
/// </summary>
public interface IQueryPostsTaxonomyOptions : IQueryOptions<WpTermId>
{
	/// <summary>
	/// Gets the taxonomies to get.
	/// </summary>
	IImmutableList<Taxonomy> Taxonomies { get; init; }

	/// <summary>
	/// Gets the posts to get taxonomies for.
	/// </summary>
	IImmutableList<WpPostId> PostIds { get; init; }

	/// <summary>
	/// Gets the sort order for taxonomy terms - will be ignored if <see cref="IQueryOptions{TId}.Sort"/>
	/// or <see cref="IQueryOptions{TId}.SortRandom"/> are used
	/// </summary>
	TaxonomySort SortBy { get; init; }
}
