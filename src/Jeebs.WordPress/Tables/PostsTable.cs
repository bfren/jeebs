// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.WordPress.Tables;

/// <summary>
/// Post Table.
/// </summary>
public sealed record class PostsTable : Table
{
	/// <summary>
	/// Gets the PostId.
	/// </summary>
	[Id]
	public string Id =>
		"ID";

	/// <summary>
	/// Gets the AuthorId.
	/// </summary>
	public string AuthorId =>
		"post_author";

	/// <summary>
	/// Gets the PublishedOn.
	/// </summary>
	public string PublishedOn =>
		"post_date";

	/// <summary>
	/// Gets the PublishedOnGmt.
	/// </summary>
	public string PublishedOnGmt =>
		"post_date_gmt";

	/// <summary>
	/// Gets the content.
	/// </summary>
	public string Content =>
		"post_content";

	/// <summary>
	/// Gets the title.
	/// </summary>
	public string Title =>
		"post_title";

	/// <summary>
	/// Gets the excerpt.
	/// </summary>
	public string Excerpt =>
		"post_excerpt";

	/// <summary>
	/// Gets the status.
	/// </summary>
	public string Status =>
		"post_status";

	/// <summary>
	/// Gets the password, which is stored as plain text and is empty unless the post is protected.
	/// </summary>
	/// <remarks>
	/// It is only selected for a model with a <c>Password</c> property, and is never inserted or updated. Don't add
	/// that property to the site's <see cref="Entities.WpPostEntity"/> type, as mapping it to this table then fails.
	/// </remarks>
	[Ignore] // not in WpPostEntity, or saving a post could remove its password, and every model would load it - #759
	public string Password =>
		"post_password";

	/// <summary>
	/// Gets the slug.
	/// </summary>
	public string Slug =>
		"post_name";

	/// <summary>
	/// Gets the LastModifiedOn.
	/// </summary>
	public string LastModifiedOn =>
		"post_modified";

	/// <summary>
	/// Gets the LastModifiedOnGmt.
	/// </summary>
	public string LastModifiedOnGmt =>
		"post_modified_gmt";

	/// <summary>
	/// Gets the ParentId.
	/// </summary>
	public string ParentId =>
		"post_parent";

	/// <summary>
	/// Gets the URL.
	/// </summary>
	public string Url =>
		"guid";

	/// <summary>
	/// Gets the type.
	/// </summary>
	public string Type =>
		"post_type";

	/// <summary>
	/// Gets the MimeType.
	/// </summary>
	public string MimeType =>
		"post_mime_type";

	/// <summary>
	/// Gets the CommentsCount.
	/// </summary>
	public string CommentsCount =>
		"comment_count";

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="prefix">Table prefix.</param>
	public PostsTable(string prefix) : base($"{prefix}posts") { }
}
