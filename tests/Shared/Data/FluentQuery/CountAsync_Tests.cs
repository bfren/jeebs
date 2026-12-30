// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Enums;

namespace Jeebs.Testing.Databases.FluentQuery_Tests;

public class CountAsync_Tests(DbServer server) : DbClient_Setup(server)
{
	[Fact]
	public async Task Counts_All_Matching_Rows__Ignoring_Sort_And_Maximum()
	{
		// Arrange
		var (_, books) = await SetupWithBooksAsync(5);

		// Act
		var result = await books.Fluent()
			.Where(x => x.Pages, Compare.MoreThan, 1)
			.Sort(x => x.Pages, SortOrder.Ascending)
			.Maximum(2)
			.CountAsync();

		// Assert
		Assert.Equal(4L, result.Unwrap());
	}
}
