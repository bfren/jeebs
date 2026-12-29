// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;
using Jeebs.Data.Query;
using Jeebs.WordPress.Entities.Ids;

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
	/// Gets whether to include the meta of posts protected with a password - default is <see langword="false"/>.
	/// </summary>
	bool IncludeProtected { get; init; }
}
