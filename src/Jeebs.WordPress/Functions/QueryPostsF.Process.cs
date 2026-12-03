// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using System.Threading.Tasks;
using Jeebs.Data.Common;
using Jeebs.WordPress.ContentFilters;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Functions;

public static partial class QueryPostsF
{
	/// <summary>
	/// Process a list of posts, adding meta / taxonomies / custom fields as required.
	/// </summary>
	/// <typeparam name="TList">List type.</typeparam>
	/// <typeparam name="TModel">Model type.</typeparam>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="posts">Posts.</param>
	/// <param name="filters">Optional content filters.</param>
	internal static Task<Result<TList>> Process<TList, TModel>(IWpDb db, IUnitOfWork unitOfWork, TList posts, params IContentFilter[] filters)
		where TList : IEnumerable<TModel>
		where TModel : IWithId<WpPostId, ulong> =>
		R.Wrap(
			posts
		)
		.BindAsync(
			x => AddMetaAsync<TList, TModel>(db, unitOfWork, x)
		)
		.BindAsync(
			x => AddCustomFieldsAsync<TList, TModel>(db, unitOfWork, x)
		)
		.BindAsync(
			x => AddTaxonomiesAsync<TList, TModel>(db, unitOfWork, x)
		)
		.BindAsync(
			x => filters.Length > 0
				? ApplyContentFilters<TList, TModel>(x, filters)
				: R.Wrap(x)
		);
}
