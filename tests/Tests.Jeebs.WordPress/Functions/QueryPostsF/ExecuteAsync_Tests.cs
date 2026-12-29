// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Query;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Functions.QueryPostsF_Tests;

public class ExecuteAsync_Tests : Query_Tests
{
	[Fact]
	public async Task Gets_Meta_Of_Protected_And_Unpublished_Posts()
	{
		// Arrange - a protected or draft post is only returned if the app asked for it, so it needs its meta
		var (db, w, v) = Setup();
		var posts = new[] { new Post { Id = IdGen.ULongId<WpPostId>() } };
		db.QueryAsync<Post>(Arg.Any<IQueryParts>(), w).Returns(posts);

		// Act
		await QueryPostsF.ExecuteAsync<Post>(
			db, w, opt => opt with { Status = PostStatus.Draft, IncludeProtected = true }
		);

		// Assert
		var meta = Assert.Single(
			db.ReceivedCalls().SelectMany(x => x.GetArguments()).OfType<IQueryParts>(),
			x => x.From.GetName() == v.Schema.PostsMeta.GetName()
		);
		Assert.Empty(meta.WhereCustom);
	}

	public sealed record class Post : WpPostEntityWithId
	{
		public MetaDictionary Meta { get; init; } = [];
	}
}
