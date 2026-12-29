// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Map;
using Jeebs.Data.Query.QueryPartsBuilder_Tests;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Enums;
using static Jeebs.WordPress.Query.PostsMetaPartsBuilder_Tests.Setup;

namespace Jeebs.WordPress.Query.PostsMetaPartsBuilder_Tests;

public class AddWhereStatus_Tests : QueryPartsBuilder_Tests<PostsMetaPartsBuilder, WpPostMetaId>
{
	protected override PostsMetaPartsBuilder GetConfiguredBuilder(IExtract extract) =>
		GetBuilder(extract);

	[Fact]
	public void Adds_Where_Clause_And_Parameter()
	{
		// Arrange
		var (builder, v) = Setup();
		var p = builder.TTest.Posts.ToString();
		var pm = builder.TTest.PostsMeta.ToString();
		var status = new PostStatus(Rnd.Str);

		// Act
		var result = builder.AddWhereStatus(v.Parts, status);

		// Assert
		var ok = result.AssertOk();
		var (clause, parameters) = Assert.Single(ok.WhereCustom);
		Assert.Equal(
			$"EXISTS (SELECT 1 FROM `{p}` " +
			$"WHERE `{p}`.`ID` = `{pm}`.`post_id` " +
			$"AND `{p}`.`post_status` = @f0_status)",
			clause
		);
		var (key, value) = Assert.Single(parameters);
		Assert.Equal("@f0_status", key);
		Assert.Equal(status, value);
	}

	[Fact]
	public void Called_Twice_Uses_Different_Parameter_Names()
	{
		// Arrange - a query fails if two filters share a parameter name - #758
		var (builder, v) = Setup();

		// Act
		var result = builder.AddWhereStatus(v.Parts, PostStatus.Publish)
			.Bind(x => builder.AddWhereStatus(x, PostStatus.Inherit));

		// Assert
		var ok = result.AssertOk();
		Assert.Collection(ok.WhereCustom,
			x => Assert.Equal("@f0_status", Assert.Single(x.parameters).Key),
			x => Assert.Equal("@f1_status", Assert.Single(x.parameters).Key)
		);
	}
}
