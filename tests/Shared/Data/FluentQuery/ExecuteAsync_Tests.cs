// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Enums;

namespace Jeebs.Testing.Databases.FluentQuery_Tests;

public class ExecuteAsync_Tests(DbServer server) : DbClient_Setup(server)
{
	[Fact]
	public async Task Returns_Single_Value()
	{
		// Arrange
		var (_, books) = await SetupWithBooksAsync(3);

		// Act
		var result = await books.Fluent()
			.Where(x => x.Pages, Compare.Equal, 2)
			.ExecuteAsync(x => x.Title);

		// Assert
		Assert.Equal("Book 2", result.Unwrap());
	}
}
