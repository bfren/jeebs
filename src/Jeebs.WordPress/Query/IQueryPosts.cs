// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using System.Threading.Tasks;
using Jeebs.Collections;
using Jeebs.Data.Common;
using Jeebs.WordPress.ContentFilters;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Query;

/// <summary>
/// Query Posts - to enable testing of static functions.
/// </summary>
public interface IQueryPosts
{
	/// <summary>
	/// Run a query and return multiple items (not paged).
	/// </summary>
	/// <typeparam name="T">Return value type.</typeparam>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="opt">Function to return query options.</param>
	/// <param name="filters">Optional content filters to apply.</param>
	Task<Result<IEnumerable<T>>> ExecuteAsync<T>(
		IWpDb db,
		IUnitOfWork unitOfWork,
		GetPostsOptions opt,
		params IContentFilter[] filters
	)
		where T : IWithId<WpPostId, ulong>;

	/// <summary>
	/// Run a query and return multiple items with paging.
	/// </summary>
	/// <typeparam name="T">Return value type.</typeparam>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="page">Page number.</param>
	/// <param name="opt">Function to return query options.</param>
	/// <param name="filters">Optional content filters to apply.</param>
	Task<Result<IPagedList<T>>> ExecuteAsync<T>(
		IWpDb db,
		IUnitOfWork unitOfWork,
		ulong page,
		GetPostsOptions opt,
		params IContentFilter[] filters
	)
		where T : IWithId<WpPostId, ulong>;
}
