// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Functions;
using Jeebs.Data.Query;

namespace Jeebs.Testing.Databases.Db_Tests;

public class QueryAsync_Tests(DbServer server) : DbClient_Setup(server)
{
	[Fact]
	public async Task With_Page__Returns_Rows_And_Total()
	{
		// Arrange
		var (db, _) = await SetupWithBooksAsync(12);

		// Act
		var result = await db.QueryAsync<Book>(2, builder => builder
			.From<BookTable>()
			.SortBy<BookTable>(t => t.Pages)
		);

		// Assert
		var page = result.Unwrap();
		Assert.Equal([11, 12], page.Select(x => x.Pages));
		Assert.Equal(12UL, page.Values.Items);
	}

	[Fact]
	public async Task Sort_Random__Returns_All_Rows()
	{
		// Arrange
		var (db, _) = await SetupWithBooksAsync(3);

		var table = new BookTable();
		var parts = new QueryParts(table)
		{
			SelectColumns = DataF.GetColumnsFromTable<Book>(table),
			SortRandom = true
		};

		// Act
		var result = await db.QueryAsync<Book>(parts);

		// Assert
		Assert.Equal([1, 2, 3], result.Unwrap().Select(x => x.Pages).Order());
	}
}
