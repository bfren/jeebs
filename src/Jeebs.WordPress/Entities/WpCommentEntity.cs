// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Entities;

/// <summary>
/// Comment entity.
/// </summary>
public abstract record class WpCommentEntity : WpCommentEntityWithId
{
	/// <summary>
	/// PostId.
	/// </summary>
	public Ids.WpPostId PostId { get; init; } = new();

	/// <summary>
	/// Gets the AuthorName.
	/// </summary>
	public string AuthorName { get; init; } = string.Empty;

	/// <summary>
	/// Gets the AuthorEmail.
	/// </summary>
	public string AuthorEmail { get; init; } = string.Empty;

	/// <summary>
	/// Gets the AuthorUrl.
	/// </summary>
	public string AuthorUrl { get; init; } = string.Empty;

	/// <summary>
	/// Gets the AuthorIp.
	/// </summary>
	public string AuthorIp { get; init; } = string.Empty;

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
	/// Gets the karma.
	/// </summary>
	public long Karma { get; init; }

	/// <summary>
	/// Gets whether the comment is approved.
	/// </summary>
	public bool IsApproved { get; init; }

	/// <summary>
	/// Gets the AuthorUserAgent.
	/// </summary>
	public string AuthorUserAgent { get; init; } = string.Empty;

	/// <summary>
	/// Gets the type.
	/// </summary>
	public CommentType Type { get; init; } = CommentType.Blank;

	/// <summary>
	/// ParentId.
	/// </summary>
	public Ids.WpCommentId ParentId { get; init; } = new();

	/// <summary>
	/// AuthorId.
	/// </summary>
	public Ids.WpUserId AuthorId { get; init; } = new();
}
