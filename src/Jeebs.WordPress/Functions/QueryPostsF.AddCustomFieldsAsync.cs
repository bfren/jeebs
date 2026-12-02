// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jeebs.Data.Common;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Functions;

public static partial class QueryPostsF
{
	/// <summary>
	/// Add custom fields to posts.
	/// </summary>
	/// <typeparam name="TList">List type.</typeparam>
	/// <typeparam name="TModel">Model type.</typeparam>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="posts">Posts.</param>
	internal static Task<Result<TList>> AddCustomFieldsAsync<TList, TModel>(IWpDb db, IUnitOfWork unitOfWork, TList posts)
		where TList : IEnumerable<TModel>
		where TModel : IWithId<WpPostId, ulong>
	{
		// If there are no posts, do nothing
		if (!posts.Any())
		{
			return R.Wrap(posts).AsTask();
		}

		// Only proceed if there are custom fields, and a meta property for this model
		var fields = GetCustomFields<TModel>();
		if (fields.Count == 0)
		{
			return R.Wrap(posts).AsTask();
		}

		// Get terms and add them to the posts
		return GetMetaDictionary<TModel>()
			.BindAsync(
				x => HydrateAsync(db, unitOfWork, posts, x, fields)
			);
	}
}
