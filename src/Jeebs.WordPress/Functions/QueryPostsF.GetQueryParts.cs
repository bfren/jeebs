// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using Jeebs.Data.Query;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Query;

namespace Jeebs.WordPress.Functions;

public static partial class QueryPostsF
{
	/// <summary>
	/// Get query parts using the specific options.
	/// </summary>
	/// <typeparam name="TModel">Return value type.</typeparam>
	/// <param name="db">IWpDb.</param>
	/// <param name="opt">Function to return query options.</param>
	internal static Result<IQueryParts> GetQueryParts<TModel>(IWpDb db, GetPostsOptions opt)
		where TModel : IWithId<WpPostId, ulong> =>
		R.Try(
			() => opt(new PostsOptions(db.Schema)),
			ErrorGettingPostsOptions
		)
		.Bind(
			x => x.ToParts<TModel>()
		);

	[Failure("Error getting posts options.")]
	private static partial Failure ErrorGettingPostsOptions(Exception e);
}
