// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.WordPress.Enums.PostType_Tests;

public class Parse_Tests
{
	public static TheoryData<string, PostType> Returns_Correct_PostType_Data =>
		new()
		{
			{ "acf", PostType.AdvancedCustomField },
			{ "attachment", PostType.Attachment },
			{ "nav_menu_item", PostType.MenuItem },
			{ "page", PostType.Page },
			{ "post", PostType.Post },
			{ "revision", PostType.Revision },
			{ "custom_css", PostType.CustomCss },
			{ "customize_changeset", PostType.CustomizeChangeset },
			{ "oembed_cache", PostType.OEmbedCache },
			{ "user_request", PostType.UserRequest },
			{ "wp_block", PostType.Block },
			{ "wp_template", PostType.Template },
			{ "wp_template_part", PostType.TemplatePart },
			{ "wp_global_styles", PostType.GlobalStyles },
			{ "wp_navigation", PostType.Navigation },
			{ "wp_font_family", PostType.FontFamily },
			{ "wp_font_face", PostType.FontFace }
		};

	[Theory]
	[MemberData(nameof(Returns_Correct_PostType_Data))]
	public void Returns_Correct_PostType(string name, PostType type)
	{
		// Arrange

		// Act
		var result = PostType.Parse(name);

		// Assert
		Assert.Same(type, result);
	}

	[Fact]
	public void Unknown_Returns_Post()
	{
		// Arrange
		var name = Rnd.Str;

		// Act
		var result = PostType.Parse(name);

		// Assert
		Assert.Same(PostType.Post, result);
	}

	[Fact]
	public void Returns_Custom_PostType()
	{
		// Arrange
		var name = Rnd.Str;
		var type = new PostType(name);
		PostType.AddCustomPostType(type);

		// Act
		var result = PostType.Parse(name);

		// Assert
		Assert.Same(type, result);
	}
}
