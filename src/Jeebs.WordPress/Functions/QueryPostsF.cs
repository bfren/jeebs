// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Functions;

/// <summary>
/// Query Posts Functions.
/// </summary>
public static partial class QueryPostsF
{
	/// <summary>
	/// Internal Post Meta type for getting meta values.
	/// </summary>
	internal sealed record class PostMeta : WpPostMetaEntity;

	/// <summary>
	/// Internal Term type for linking terms with posts.
	/// </summary>
	internal sealed record class Term : TermList.Term
	{
		/// <summary>
		/// Gets the post ID, which enables query for multiple posts and multiple taxonomies.
		/// </summary>
		public ulong PostId { get; init; }

		/// <summary>
		/// Gets the taxonomy, which enables query for multiple posts and multiple taxonomies.
		/// </summary>
		public Taxonomy Taxonomy { get; init; } = Taxonomy.Blank;
	}
}
