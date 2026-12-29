// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jeebs.Collections;
using Jeebs.Data.Common;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Functions;

public static partial class QueryPostsF
{
	/// <summary>
	/// Add meta dictionary to posts.
	/// </summary>
	/// <typeparam name="TList">List type.</typeparam>
	/// <typeparam name="TModel">Model type.</typeparam>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="posts">Posts.</param>
	internal static Task<Result<TList>> AddMetaAsync<TList, TModel>(IWpDb db, IUnitOfWork unitOfWork, TList posts)
		where TList : IEnumerable<TModel>
		where TModel : IWithId<WpPostId, ulong>
	{
		// If there are no posts, do nothing
		if (!posts.Any())
		{
			return R.Wrap(posts).AsTask();
		}

		// Get Meta values
		return GetMetaDictionary<TModel>()
			.MatchAsync(
				fOk: x =>
				{
					var ids = posts.Select(p => p.Id).ToImmutableList();

					// The posts have already been returned, so get their meta even if they are protected (#782), and
					// whatever their status (#783)
					var meta = QueryPostsMetaF.ExecuteAsync<PostMeta>(
						db, unitOfWork, opt => opt with { PostIds = ids, Status = M.None, IncludeProtected = true }
					);

					return from postMeta in meta
						   from withMeta in SetMeta(posts, [.. postMeta], x)
						   select posts;
				},
				fFail: f =>
				{
					db.Log.Failure(f);
					return posts;
				}
			);
	}
}
