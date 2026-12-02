// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;

namespace Jeebs.WordPress.Entities;

/// <summary>
/// Link entity.
/// </summary>
public abstract record class WpLinkEntity : WpLinkEntityWithId
{
	/// <summary>
	/// Gets the URL.
	/// </summary>
	public string Url { get; init; } = string.Empty;

	/// <summary>
	/// Gets the title.
	/// </summary>
	public string Title { get; init; } = string.Empty;

	/// <summary>
	/// Gets the image.
	/// </summary>
	public string Image { get; init; } = string.Empty;

	/// <summary>
	/// Gets the target.
	/// </summary>
	public string Target { get; init; } = string.Empty;

	/// <summary>
	/// CategoryId.
	/// </summary>
	public Ids.WpTermId CategoryId { get; init; } = new();

	/// <summary>
	/// Gets the description.
	/// </summary>
	public string Description { get; init; } = string.Empty;

	/// <summary>
	/// Gets whether the link is visible.
	/// </summary>
	public bool Visible { get; init; }

	/// <summary>
	/// OwnerId.
	/// </summary>
	public Ids.WpUserId OwnerId { get; init; } = new();

	/// <summary>
	/// Gets the rating.
	/// </summary>
	public ulong Rating { get; init; }

	/// <summary>
	/// Gets the LastUpdatedOn.
	/// </summary>
	public DateTime LastUpdatedOn { get; init; }

	/// <summary>
	/// Gets the rel.
	/// </summary>
	public string Rel { get; init; } = string.Empty;

	/// <summary>
	/// Gets the notes.
	/// </summary>
	public string Notes { get; init; } = string.Empty;

	/// <summary>
	/// Gets the Rss.
	/// </summary>
	public string Rss { get; init; } = string.Empty;
}
