// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Enums;
using Jeebs.Data.Map;
using Jeebs.Data.Query.QueryPartsBuilder_Tests;
using Jeebs.WordPress.Entities.Ids;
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
		var result = builder.AddWhereNotProtected(v.Parts).Unwrap();

		// Assert
		AssertWhere(v.Parts, result, Post.Password, Compare.Equal, string.Empty);
	}
}
