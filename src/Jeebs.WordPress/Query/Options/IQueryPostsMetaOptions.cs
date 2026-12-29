// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;
using Jeebs.Data.Query;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Query.Options;

/// <summary>
/// Query Posts Meta Options.
/// </summary>
public interface IQueryPostsMetaOptions : IQueryOptions<WpPostMetaId>
{
	/// <summary>
	/// Gets the single post to get meta for.
	/// </summary>
	WpPostId? PostId { get; init; }

	/// <summary>
	/// Gets the posts to get meta for.
	/// </summary>
	IImmutableList<WpPostId> PostIds { get; init; }

	/// <summary>
	/// Gets the only key to return.
	/// </summary>
	string? Key { get; init; }

	/// <summary>
	/// Gets the status of the posts to get meta for, or <see cref="None"/> for any status - default is
	/// <see cref="PostStatus.Publish"/>.
	/// </summary>
	/// <remarks>
	/// Attachments and revisions both have the status <see cref="PostStatus.Inherit"/>, so their meta is left out by
	/// default. The status of their parent is not checked: <see cref="PostStatus.Inherit"/> also returns the meta of
	/// those that belong to a draft or private post, and of attachments that belong to a protected one.
	/// </remarks>
	Maybe<PostStatus> Status { get; init; }

	/// <summary>
	/// Gets whether to include the meta of posts protected with a password - default is <see langword="false"/>.
	/// </summary>
	bool IncludeProtected { get; init; }
}
