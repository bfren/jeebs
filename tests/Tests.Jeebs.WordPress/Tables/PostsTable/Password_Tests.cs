// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Map;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Functions;

namespace Jeebs.WordPress.Tables.PostsTable_Tests;

public class Password_Tests
{
	private static PostsTable Setup()
	{
		var table = new WpDbSchema(Rnd.Str).Posts;
		_ = Map<Post>.To(table);
		return table;
	}

	[Fact]
	public void Not_Selected_For_Entity()
	{
		// Arrange
		var table = Setup();

		// Act
		var result = Extract<Post>.From(table).Unwrap();

		// Assert
		Assert.DoesNotContain(result, x => x.ColName == table.Password);
	}

	[Fact]
	public void Selected_For_Model_With_Password()
	{
		// Arrange
		var table = Setup();

		// Act
		var result = Extract<PostWithPassword>.From(table).Unwrap();

		// Assert
		Assert.Contains(result, x => x.ColName == table.Password);
	}

	[Fact]
	public void Not_Updated()
	{
		// Arrange - writing the password could remove it, making a protected post public
		var table = Setup();
		var client = DbF.CreateClient();

		// Act
		var r0 = client.GetUpdateQuery<Post, Post>().Unwrap();
		var r1 = client.GetUpdateQuery<Post, PostWithPassword>().Unwrap();

		// Assert
		Assert.Contains(table.Title, r0, StringComparison.Ordinal);
		Assert.DoesNotContain(table.Password, r0, StringComparison.Ordinal);
		Assert.Contains(table.Title, r1, StringComparison.Ordinal);
		Assert.DoesNotContain(table.Password, r1, StringComparison.Ordinal);
	}

	public sealed record class Post : WpPostEntity;

	public sealed record class PostWithPassword : WpPostEntityWithId
	{
		public string Title { get; init; } = string.Empty;

		public string Password { get; init; } = string.Empty;
	}
}
