// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Enums;

namespace Jeebs.Testing.Databases.FluentQuery_Tests;

public class QueryAsync_Tests(DbServer server) : DbClient_Setup(server)
{
	[Fact]
	public async Task Where__Returns_Matching_Rows()
	{
		// Arrange
		var (_, books) = await SetupWithBooksAsync(5);

		// Act
		var result = await books.Fluent()
			.Where(x => x.Pages, Compare.MoreThan, 1)
			.Where(x => x.Title, Compare.Like, "Book%")
			.WhereIn(x => x.Pages, [1, 2, 4])
			.QueryAsync<Book>();

		// Assert
		Assert.Equal([2, 4], result.Unwrap().Select(x => x.Pages).Order());
	}

	[Fact]
	public async Task Custom_Where__Returns_Matching_Rows()
	{
		// Arrange
		var (db, books) = await SetupWithBooksAsync(5);

		// Act
		var result = await books.Fluent()
			.Where(x => x.Pages, Compare.LessThan, 5)
			.Where($"book_pages >= {db.Client.GetParamRef("least")}", new { least = 4 })
			.QueryAsync<Book>();

		// Assert
		Assert.Equal([4], result.Unwrap().Select(x => x.Pages));
	}

	[Fact]
	public async Task Sort_Maximum_And_Skip__Returns_Rows_In_Order()
	{
		// Arrange
		var (_, books) = await SetupWithBooksAsync(5);

		// Act
		var result = await books.Fluent()
			.Where(x => x.Pages, Compare.MoreThan, 0)
			.Sort(x => x.Pages, SortOrder.Descending)
			.Maximum(2)
			.Skip(1)
			.QueryAsync<Book>();

		// Assert
		Assert.Equal([4, 3], result.Unwrap().Select(x => x.Pages));
	}

	[Theory]
	[InlineData(2, 0, 2)]
	[InlineData(0, 2, 3)]
	[InlineData(2, 4, 1)]
	public async Task Maximum_And_Skip_Without_Sort__Returns_Number_Of_Rows(int maximum, int skip, int expected)
	{
		// Arrange
		var (_, books) = await SetupWithBooksAsync(5);

		// Act
		var result = await books.Fluent()
			.Where(x => x.Pages, Compare.MoreThan, 0)
			.Maximum((ulong)maximum)
			.Skip((ulong)skip)
			.QueryAsync<Book>();

		// Assert
		Assert.Equal(expected, result.Unwrap().Count());
	}
}
