// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Entities;

/// <summary>
/// Post entity.
/// </summary>
public abstract record class WpPostEntity : WpPostEntityWithId
{
	/// <summary>
	/// AuthorId.
	/// </summary>
	public Ids.WpUserId AuthorId { get; init; } = new();

	/// <summary>
	/// Gets the PublishedOn.
	/// </summary>
	public DateTime PublishedOn { get; init; }

	/// <summary>
	/// Gets the PublishedOnGmt.
	/// </summary>
	public DateTime PublishedOnGmt { get; init; }

	/// <summary>
	/// Gets the content.
	/// </summary>
	public string Content { get; init; } = string.Empty;

	/// <summary>
	/// Gets the title.
	/// </summary>
	public string Title { get; init; } = string.Empty;

	/// <summary>
	/// Gets the excerpt.
	/// </summary>
	public string Excerpt { get; init; } = string.Empty;

	/// <summary>
	/// Gets the status.
	/// </summary>
	public PostStatus Status { get; init; } = PostStatus.Draft;

	/// <summary>
	/// Gets the password, stored as plain text - empty unless the post is protected.
	/// </summary>
	public string Password { get; init; } = string.Empty;

	/// <summary>
	/// Gets the slug.
	/// </summary>
	public string Slug { get; init; } = string.Empty;

	/// <summary>
	/// Gets the LastModifiedOn.
	/// </summary>
	public DateTime LastModifiedOn { get; init; }

	/// <summary>
	/// Gets the LastModifiedOnGmt.
	/// </summary>
	public DateTime LastModifiedOnGmt { get; init; }

	/// <summary>
	/// ParentId.
	/// </summary>
	public Ids.WpPostId ParentId { get; init; } = new();

	/// <summary>
	/// Gets the URL.
	/// </summary>
	public string Url { get; init; } = string.Empty;

	/// <summary>
	/// Gets the type.
	/// </summary>
	public PostType Type { get; init; } = PostType.Post;

	/// <summary>
	/// Gets the MimeType.
	/// </summary>
	public MimeType MimeType { get; init; } = MimeType.Blank;

	/// <summary>
	/// Gets the CommentsCount.
	/// </summary>
	public ulong CommentsCount { get; init; }
}
