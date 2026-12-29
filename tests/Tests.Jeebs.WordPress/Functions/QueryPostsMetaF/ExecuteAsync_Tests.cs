// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Query;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Functions.QueryPostsMetaF_Tests;

public class ExecuteAsync_Tests : Query_Tests
{
	[Fact]
	public async Task Catches_Opt_Exception_Returns_None_With_ErrorGettingQueryAttachmentsOptionsMsg()
	{
		// Arrange
		var (db, w, _) = Setup();

		// Act
		var result = await QueryPostsMetaF.ExecuteAsync<Test>(db, w, _ => throw new Exception());

		// Assert
		_ = result.AssertFailure("Error getting query posts meta options.");
	}

	[Fact]
	public async Task Calls_Db_QueryAsync()
	{
		// Arrange
		var (db, w, _) = Setup();

		// Act
		await QueryPostsMetaF.ExecuteAsync<Test>(db, w, opt => opt);

		// Assert
		await db.Received().QueryAsync<Test>(Arg.Any<IQueryParts>(), w);
	}

	[Fact]
	public async Task Only_Gets_Meta_Of_Published_Posts_By_Default()
	{
		// Arrange
		var (db, w, _) = Setup();

		// Act
		await QueryPostsMetaF.ExecuteAsync<Test>(db, w, opt => opt);

		// Assert
		var parts = Assert.Single(db.ReceivedCalls().SelectMany(x => x.GetArguments()).OfType<IQueryParts>());
		var (_, parameters) = Assert.Single(parts.WhereCustom, x => x.clause.Contains("post_status"));
		var (_, value) = Assert.Single(parameters);
		Assert.Equal(PostStatus.Publish, value);
	}

	public record class Test : WpPostMetaEntity;
}
