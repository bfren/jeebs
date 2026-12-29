// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Query;

namespace Jeebs.WordPress.Query;

/// <inheritdoc cref="Options.IQueryPostsOptions"/>
public sealed record class PostsOptions : Options.PostsOptions
{
	/// <summary>
	/// Internal creation only.
	/// </summary>
	/// <param name="schema">IWpDbSchema.</param>
	internal PostsOptions(IWpDbSchema schema) : base(schema, new PostsPartsBuilder(schema)) { }

	/// <summary>
	/// Allow Builder to be injected.
	/// </summary>
	/// <param name="schema">IWpDbSchema.</param>
	/// <param name="builder">IQueryPostsPartsBuilder.</param>
	internal PostsOptions(IWpDbSchema schema, IQueryPostsPartsBuilder builder) : base(schema, builder) { }

	/// <inheritdoc/>
	protected override Result<QueryParts> Build(Result<QueryParts> parts) =>
		base.Build(
			parts
		)
		.Bind(
			x => Builder.AddWhereType(x, Type)
		)
		.Bind(
			x => Builder.AddWhereStatus(x, Status)
		)
		.Bind(
			x => IncludeProtected
				? R.Wrap(x)
				: Builder.AddWhereNotProtected(x, Type)
		)
		.Bind(
			x => !string.IsNullOrEmpty(SearchText)
				? Builder.AddWhereSearch(x, SearchFields, SearchComparison, SearchText)
				: R.Wrap(x)
		)
		.Bind(
			x => FromDate is not null
				? Builder.AddWherePublishedFrom(x, FromDate)
				: R.Wrap(x)
		)
		.Bind(
			x => ToDate is not null
				? Builder.AddWherePublishedTo(x, ToDate)
				: R.Wrap(x)
		)
		.Bind(
			x => ParentId is not null
				? Builder.AddWhereParentId(x, ParentId)
				: R.Wrap(x)
		)
		.Bind(
			x => Taxonomies.Count > 0
				? Builder.AddWhereTaxonomies(x, Taxonomies)
				: R.Wrap(x)
		)
		.Bind(
			x => CustomFields.Count > 0
				? Builder.AddWhereCustomFields(x, CustomFields)
				: R.Wrap(x)
		);
}
