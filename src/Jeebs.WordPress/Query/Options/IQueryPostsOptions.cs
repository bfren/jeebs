// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using Jeebs.Collections;
using Jeebs.Data.Enums;
using Jeebs.Data.Query;
using Jeebs.WordPress.CustomFields;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Query.Options;

/// <summary>
/// Query Posts Options.
/// </summary>
public interface IQueryPostsOptions : IQueryOptions<WpPostId>
{
	/// <summary>
	/// Gets the search post type - default is <see cref="PostType.Post"/>.
	/// </summary>
	PostType Type { get; init; }

	/// <summary>
	/// Gets the search post status - default is <see cref="PostStatus.Publish"/>.
	/// </summary>
	PostStatus Status { get; init; }

	/// <summary>
	/// Gets whether to include posts protected with a password - default is <see langword="false"/>.
	/// </summary>
	/// <remarks>
	/// WordPress keeps the status of a protected post as <see cref="PostStatus.Publish"/>, and its content is returned
	/// without checking the password. Attachment custom fields always load their file, even if it is protected.
	/// A revision has no password of its own, even if its parent is protected.
	/// </remarks>
	bool IncludeProtected { get; init; }

	/// <summary>
	/// Gets the search post text.
	/// </summary>
	string? SearchText { get; init; }

	/// <summary>
	/// Gets the search text fields.
	/// </summary>
	SearchPostField SearchFields { get; init; }

	/// <summary>
	/// Gets the search text comparison (should normally be <see cref="Compare.Equal"/> or <see cref="Compare.Like"/>).
	/// </summary>
	Compare SearchComparison { get; init; }

	/// <summary>
	/// Gets the search post published from.
	/// </summary>
	DateTime? FromDate { get; init; }

	/// <summary>
	/// Gets the search post published to.
	/// </summary>
	DateTime? ToDate { get; init; }

	/// <summary>
	/// Gets the parent ID.
	/// </summary>
	WpPostId? ParentId { get; init; }

	/// <summary>
	/// Search post taxonomies.
	/// </summary>
	IImmutableList<(Taxonomy taxonomy, WpTermId id)> Taxonomies { get; init; }

	/// <summary>
	/// Search custom fields.
	/// </summary>
	IImmutableList<(ICustomField field, Compare cmp, object value)> CustomFields { get; init; }
}
