// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data;
using Jeebs.Data.Repository;

namespace Jeebs.Testing.Databases;

/// <summary>
/// Each database creates the table in its own way, and the tests are the same - #803.
/// </summary>
public abstract class DataSetup
{
	/// <summary>
	/// Create an empty books table.
	/// </summary>
	protected abstract Task<(IDb db, IRepository<Book, BookId> books)> SetupAsync();

	/// <summary>
	/// Create a books table with <paramref name="count"/> rows: 'Book 1' has one page, 'Book 2' has two, and so on.
	/// </summary>
	protected async Task<(IDb db, IRepository<Book, BookId> books)> SetupWithBooksAsync(int count)
	{
		var (db, books) = await SetupAsync();
		for (var i = 1; i <= count; i++)
		{
			_ = (await books.CreateAsync(new() { Title = $"Book {i}", Pages = i })).Unwrap();
		}

		return (db, books);
	}
}
