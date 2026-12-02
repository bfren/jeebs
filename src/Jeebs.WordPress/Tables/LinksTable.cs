// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.WordPress.Tables;

/// <summary>
/// Link Table.
/// </summary>
public sealed record class LinksTable : Table
{
	/// <summary>
	/// Gets the LinkId.
	/// </summary>
	[Id]
	public string Id =>

		"link_id";

	/// <summary>
	/// Gets the URL.
	/// </summary>
	public string Url =>

		"link_url";

	/// <summary>
	/// Gets the title.
	/// </summary>
	public string Title =>

		"link_name";

	/// <summary>
	/// Gets the image.
	/// </summary>
	public string Image =>
		"link_image";

	/// <summary>
	/// Gets the target.
	/// </summary>
	public string Target =>
		"link_target";

	/// <summary>
	/// Gets the CategoryId.
	/// </summary>
	public string CategoryId =>
		"link_category";

	/// <summary>
	/// Gets the description.
	/// </summary>
	public string Description =>
		"link_description";

	/// <summary>
	/// Gets the Visible.
	/// </summary>
	public string Visible =>
		"link_visible";

	/// <summary>
	/// Gets the OwnerId.
	/// </summary>
	public string OwnerId =>
		"link_owner";

	/// <summary>
	/// Gets the rating.
	/// </summary>
	public string Rating =>
		"link_rating";

	/// <summary>
	/// Gets the LastUpdatedOn.
	/// </summary>
	public string LastUpdatedOn =>
		"link_updated";

	/// <summary>
	/// Gets the rel.
	/// </summary>
	public string Rel =>
		"link_rel";

	/// <summary>
	/// Gets the notes.
	/// </summary>
	public string Notes =>
		"link_notes";

	/// <summary>
	/// Gets the Rss.
	/// </summary>
	public string Rss =>
		"link_rss";

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="prefix">Table prefix.</param>
	public LinksTable(string prefix) : base($"{prefix}links") { }
}
