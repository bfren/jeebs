// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.WordPress.Tables;

/// <summary>
/// Comment Table.
/// </summary>
public sealed record class CommentsTable : Table
{
	/// <summary>
	/// Gets the CommentId.
	/// </summary>
	[Id]
	public string Id =>
		"comment_ID";

	/// <summary>
	/// Gets the PostId.
	/// </summary>
	public string PostId =>
		"comment_post_ID";

	/// <summary>
	/// Gets the AuthorName.
	/// </summary>
	public string AuthorName =>
		"comment_author";

	/// <summary>
	/// Gets the AuthorEmail.
	/// </summary>
	public string AuthorEmail =>
		"comment_author_email";

	/// <summary>
	/// Gets the AuthorUrl.
	/// </summary>
	public string AuthorUrl =>
		"comment_author_url";

	/// <summary>
	/// Gets the AuthorIp.
	/// </summary>
	public string AuthorIp =>
		"comment_author_IP";

	/// <summary>
	/// Gets the PublishedOn.
	/// </summary>
	public string PublishedOn =>
		"comment_date";

	/// <summary>
	/// Gets the PublishedOnGmt.
	/// </summary>
	public string PublishedOnGmt =>
		"comment_date_gmt";

	/// <summary>
	/// Gets the content.
	/// </summary>
	public string Content =>
		"comment_content";

	/// <summary>
	/// Gets the karma.
	/// </summary>
	public string Karma =>
		"comment_karma";

	/// <summary>
	/// Gets the IsApproved.
	/// </summary>
	public string IsApproved =>
		"comment_approved";

	/// <summary>
	/// Gets the AuthorUserAgent.
	/// </summary>
	public string AuthorUserAgent =>
		"comment_agent";

	/// <summary>
	/// Gets the type.
	/// </summary>
	public string Type =>
		"comment_type";

	/// <summary>
	/// Gets the ParentId.
	/// </summary>
	public string ParentId =>
		"comment_parent";

	/// <summary>
	/// Gets the AuthorId.
	/// </summary>
	public string AuthorId =>
		"user_id";

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="prefix">Table prefix.</param>
	public CommentsTable(string prefix) : base($"{prefix}comments") { }
}
