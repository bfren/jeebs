// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;
using Jeebs.Data.Query;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Query;

/// <inheritdoc cref="IQueryPartsBuilder{TId}"/>
public interface IQueryPostsMetaPartsBuilder : IQueryPartsBuilder<WpPostMetaId>
{
	/// <summary>
	/// Add Where Post ID.
	/// </summary>
	/// <param name="parts">QueryParts.</param>
	/// <param name="postId">Post ID.</param>
	/// <param name="postIds">Post IDs.</param>
	Result<QueryParts> AddWherePostId(QueryParts parts, WpPostId? postId, IImmutableList<WpPostId> postIds);

	/// <summary>
	/// Add Where Meta Key.
	/// </summary>
	/// <param name="parts">QueryParts.</param>
	/// <param name="key">Meta Key.</param>
	Result<QueryParts> AddWhereKey(QueryParts parts, string? key);

	/// <summary>
	/// Add Where the status of the meta's post.
	/// </summary>
	/// <param name="parts">QueryParts.</param>
	/// <param name="status">Post Status.</param>
	Result<QueryParts> AddWhereStatus(QueryParts parts, PostStatus status);

	/// <summary>
	/// Add Where the meta's post, or its parent if it is a revision, is not protected with a password.
	/// </summary>
	/// <param name="parts">QueryParts.</param>
	Result<QueryParts> AddWhereNotProtected(QueryParts parts);
}
