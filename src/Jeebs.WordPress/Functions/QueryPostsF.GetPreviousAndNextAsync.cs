// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Linq;
using System.Threading.Tasks;
using Jeebs.Data.Common;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Query;

namespace Jeebs.WordPress.Functions;

public static partial class QueryPostsF
{
	/// <summary>
	/// Get Previous and Next posts, if they exist, for the specified query options.
	/// </summary>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="currentId">Current Post ID.</param>
	/// <param name="opt">Function to return query options.</param>
	internal static Task<Result<(WpPostId? prev, WpPostId? next)>> GetPreviousAndNextAsync(
		IWpDb db,
		IUnitOfWork unitOfWork,
		WpPostId currentId,
		GetPostsOptions opt
	) =>
		ExecuteAsync<PostWithId>(
			db, unitOfWork, x => opt(x) with { Maximum = null }
		)
		.MapAsync(
			x => x.Select(p => p.Id.Value).ToList()
		)
		.MapAsync(
			x => GetPreviousAndNext(currentId.Value, x)
		);

	private sealed record class PostWithId : WpPostEntityWithId;
}
