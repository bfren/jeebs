// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;

namespace Jeebs.WordPress.Enums;

/// <summary>
/// PostType enumeration.
/// </summary>
public sealed record class PostType : Enumerated
{
	/// <summary>
	/// Create new value.
	/// </summary>
	/// <param name="name">Value name.</param>
	public PostType(string name) : base(name) { }

	#region Default Post Types

	/// <summary>
	/// Post.
	/// </summary>
	public static readonly PostType Post = new("post");

	/// <summary>
	/// Page.
	/// </summary>
	public static readonly PostType Page = new("page");

	/// <summary>
	/// Revision.
	/// </summary>
	public static readonly PostType Revision = new("revision");

	/// <summary>
	/// Attachment.
	/// </summary>
	public static readonly PostType Attachment = new("attachment");

	/// <summary>
	/// Menu Item.
	/// </summary>
	public static readonly PostType MenuItem = new("nav_menu_item");

	/// <summary>
	/// Advanced Custom Field.
	/// </summary>
	public static readonly PostType AdvancedCustomField = new("acf");

	/// <summary>
	/// Additional CSS from the Customizer.
	/// </summary>
	public static readonly PostType CustomCss = new("custom_css");

	/// <summary>
	/// Unpublished Customizer changes.
	/// </summary>
	public static readonly PostType CustomizeChangeset = new("customize_changeset");

	/// <summary>
	/// Cached oEmbed response.
	/// </summary>
	public static readonly PostType OEmbedCache = new("oembed_cache");

	/// <summary>
	/// Personal data export or erasure request.
	/// </summary>
	public static readonly PostType UserRequest = new("user_request");

	/// <summary>
	/// Reusable block / synced pattern.
	/// </summary>
	public static readonly PostType Block = new("wp_block");

	/// <summary>
	/// Block theme template.
	/// </summary>
	public static readonly PostType Template = new("wp_template");

	/// <summary>
	/// Block theme template part.
	/// </summary>
	public static readonly PostType TemplatePart = new("wp_template_part");

	/// <summary>
	/// Block theme global styles.
	/// </summary>
	public static readonly PostType GlobalStyles = new("wp_global_styles");

	/// <summary>
	/// Navigation menu (block themes).
	/// </summary>
	public static readonly PostType Navigation = new("wp_navigation");

	/// <summary>
	/// Font family.
	/// </summary>
	public static readonly PostType FontFamily = new("wp_font_family");

	/// <summary>
	/// Font face.
	/// </summary>
	public static readonly PostType FontFace = new("wp_font_face");

	#endregion Default Post Types

	/// <summary>
	/// Gets the list of all post types
	/// Must be static so it is thread safe
	/// </summary>
	private static HashSet<PostType> All { get; }

	internal static HashSet<PostType> AllTest() =>
		[.. Snapshot(All)];

	/// <summary>
	/// Populate set of post types.
	/// </summary>
	static PostType() =>
		All = [with([
			Post, Page, Revision, Attachment, MenuItem, AdvancedCustomField, CustomCss, CustomizeChangeset,
			OEmbedCache, UserRequest, Block, Template, TemplatePart, GlobalStyles, Navigation, FontFamily, FontFace
		])];

	/// <summary>
	/// Add a custom post type.
	/// </summary>
	/// <param name="type">PostType to add.</param>
	public static bool AddCustomPostType(PostType type) =>
		Add(All, type);

	/// <summary>
	/// Parse PostType value name.
	/// </summary>
	/// <param name="name">Value name.</param>
	public static PostType Parse(string name) =>
		Parse(name, Snapshot(All)).Unwrap(_ => Post);
}
