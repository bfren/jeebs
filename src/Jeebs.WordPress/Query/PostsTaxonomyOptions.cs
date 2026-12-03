// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Query;

namespace Jeebs.WordPress.Query;

/// <inheritdoc cref="Options.IQueryPostsTaxonomyOptions"/>
public sealed record class PostsTaxonomyOptions : Options.PostsTaxonomyOptions
{
	/// <summary>
	/// Internal creation only.
	/// </summary>
	/// <param name="schema">IWpDbSchema.</param>
	internal PostsTaxonomyOptions(IWpDbSchema schema) : base(schema, new PostsTaxonomyPartsBuilder(schema)) { }

	/// <summary>
	/// Allow Builder to be injected.
	/// </summary>
	/// <param name="schema">IWpDbSchema.</param>
	/// <param name="builder">IQueryPostsTaxonomyPartsBuilder.</param>
	internal PostsTaxonomyOptions(IWpDbSchema schema, IQueryPostsTaxonomyPartsBuilder builder) : base(schema, builder) { }

	/// <inheritdoc/>
	protected override Result<QueryParts> Build(Result<QueryParts> parts) =>
		base.Build(
			parts
		)
		.Bind(
			x => Builder.AddInnerJoin(x, T.Terms, t => t.Id, T.TermTaxonomies, tx => tx.TermId)
		)
		.Bind(
			x => Builder.AddInnerJoin(x, T.TermTaxonomies, tx => tx.Id, T.TermRelationships, tr => tr.TermTaxonomyId)
		)
		.Bind(
			x => Id?.Value > 0 || Ids.Count > 0
				? Builder.AddWhereId(x, Id, Ids)
				: R.Wrap(x)
		)
		.Bind(
			x => Taxonomies.Count > 0
				? Builder.AddWhereTaxonomies(x, Taxonomies)
				: R.Wrap(x)
		)
		.Bind(
			x => PostIds.Count > 0
				? Builder.AddWherePostIds(x, PostIds)
				: R.Wrap(x)
		)
		.Bind(
			x => Builder.AddSort(x, SortRandom, Sort, SortBy)
		);
}
