// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Map;
using Jeebs.Data.Query.QueryPartsBuilder_Tests;
using Jeebs.WordPress.Entities.Ids;
using static Jeebs.WordPress.Query.PostsMetaPartsBuilder_Tests.Setup;

namespace Jeebs.WordPress.Query.PostsMetaPartsBuilder_Tests;

public class AddWhereNotProtected_Tests : QueryPartsBuilder_Tests<PostsMetaPartsBuilder, WpPostMetaId>
{
	protected override PostsMetaPartsBuilder GetConfiguredBuilder(IExtract extract) =>
		GetBuilder(extract);

	[Fact]
	public void Adds_Where_Clause()
	{
		// Arrange
		var (builder, v) = Setup();
		var p = builder.TTest.Posts.ToString();
		var pm = builder.TTest.PostsMeta.ToString();

		// Act
		var result = builder.AddWhereNotProtected(v.Parts);

		// Assert
		var ok = result.AssertOk();
		var (clause, parameters) = Assert.Single(ok.WhereCustom);
		Assert.Equal(
			$"NOT EXISTS (SELECT 1 FROM `{p}` " +
			$"WHERE `{p}`.`ID` = `{pm}`.`post_id` " +
			$"AND (`{p}`.`post_password` NOT LIKE '' " +
			$"OR (`{p}`.`post_type` = 'revision' AND EXISTS (SELECT 1 FROM `{p}` AS `parent` " +
			$"WHERE `parent`.`ID` = `{p}`.`post_parent` " +
			"AND `parent`.`post_password` NOT LIKE ''))))",
			clause
		);
		Assert.Empty(parameters);
	}
}
