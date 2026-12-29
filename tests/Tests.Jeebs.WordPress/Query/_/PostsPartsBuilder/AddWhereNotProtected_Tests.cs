// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Enums;
using Jeebs.Data.Map;
using Jeebs.Data.Query.QueryPartsBuilder_Tests;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Enums;
using static Jeebs.WordPress.Query.PostsPartsBuilder_Tests.Setup;

namespace Jeebs.WordPress.Query.PostsPartsBuilder_Tests;

public class AddWhereNotProtected_Tests : QueryPartsBuilder_Tests<PostsPartsBuilder, WpPostId>
{
	protected override PostsPartsBuilder GetConfiguredBuilder(IExtract extract) =>
		GetBuilder(extract);

	[Fact]
	public void Adds_Empty_Password_To_Where()
	{
		// Arrange
		var (builder, v) = Setup();

		// Act
		var result = builder.AddWhereNotProtected(v.Parts, PostType.Post).Unwrap();

		// Assert
		AssertWhere(v.Parts, result, Post.Password, Compare.Like, string.Empty);
		Assert.Empty(result.WhereCustom);
	}

	[Theory]
	[InlineData("revision")]
	[InlineData("Revision")] // MySQL ignores case, so this finds revisions too
	public void Revision_Also_Checks_Parent_Password(string type)
	{
		// Arrange
		var (builder, v) = Setup();
		var p = builder.TTest.Posts.ToString();

		// Act
		var result = builder.AddWhereNotProtected(v.Parts, new PostType(type)).Unwrap();

		// Assert
		AssertWhere(v.Parts, result, Post.Password, Compare.Like, string.Empty);
		var (clause, parameters) = Assert.Single(result.WhereCustom);
		Assert.Equal(
			$"NOT EXISTS (SELECT 1 FROM `{p}` AS `parent` " +
			$"WHERE `parent`.`ID` = `{p}`.`post_parent` " +
			"AND `parent`.`post_password` NOT LIKE '')",
			clause
		);
		Assert.Empty(parameters);
	}
}
