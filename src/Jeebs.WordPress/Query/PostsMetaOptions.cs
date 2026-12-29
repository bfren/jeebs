// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Query;

namespace Jeebs.WordPress.Query;

/// <inheritdoc cref="Options.IQueryPostsMetaOptions"/>
public sealed record class PostsMetaOptions : Options.PostsMetaOptions
{
	/// <summary>
	/// Internal creation only.
	/// </summary>
	/// <param name="schema">IWpDbSchema.</param>
	internal PostsMetaOptions(IWpDbSchema schema) : this(schema, new PostsMetaPartsBuilder(schema)) { }

	/// <summary>
	/// Allow Builder to be injected.
	/// </summary>
	/// <param name="schema">IWpDbSchema.</param>
	/// <param name="builder">IQueryPostsMetaPartsBuilder.</param>
	internal PostsMetaOptions(IWpDbSchema schema, IQueryPostsMetaPartsBuilder builder) : base(schema, builder) =>
		Maximum = null;

	/// <inheritdoc/>
	protected override Result<QueryParts> Build(Result<QueryParts> parts) =>
		base.Build(
			parts
		)
		.Bind(
			x => PostId?.Value > 0 || PostIds.Count > 0
				? Builder.AddWherePostId(x, PostId, PostIds)
				: R.Wrap(x)
		)
		.Bind(
			x => !string.IsNullOrEmpty(Key)
				? Builder.AddWhereKey(x, Key)
				: R.Wrap(x)
		)
		.Bind(
			x => Status.Match(
				fNone: () => R.Wrap(x),
				fSome: s => Builder.AddWhereStatus(x, s)
			)
		)
		.Bind(
			x => IncludeProtected
				? R.Wrap(x)
				: Builder.AddWhereNotProtected(x)
		);
}
