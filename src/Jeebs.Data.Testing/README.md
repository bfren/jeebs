# Jeebs.Data.Testing

Helps you unit test code that uses `Fluent()` queries from Jeebs repositories, without a database.

## Install

```bash
dotnet add package Jeebs.Data.Testing --prerelease
```

It is for test projects that use [NSubstitute](https://nsubstitute.github.io) and [xUnit v3](https://xunit.net).

## Usage

Suppose you want to test this class:

```csharp
using Jeebs.Data.Common;
using Jeebs.Data.Enums;
using Wrap;

public sealed class BookFinder(IRepository<Book, BookId> books)
{
	public Task<Result<IEnumerable<Book>>> ByAuthor(string author) =>
		books.Fluent()
			.Where(x => x.Author, Compare.Equal, author)
			.Sort(x => x.Title, SortOrder.Ascending)
			.QueryAsync<Book>();
}
```

`CreateSubstitute` makes a fake query, and `AssertCalls` checks each call made to it, in order:

```csharp
using Jeebs.Data.Common;
using Jeebs.Data.Enums;
using Jeebs.Data.Testing.Query;
using NSubstitute;
using Xunit;

public class BookFinderTests
{
	[Fact]
	public async Task ByAuthor_Filters_By_Author_And_Sorts_By_Title()
	{
		// Arrange
		var fluent = FluentQueryHelper.CreateSubstitute<Book, BookId>();
		var books = Substitute.For<IRepository<Book, BookId>>();
		books.Fluent().Returns(fluent);

		// Act
		_ = await new BookFinder(books).ByAuthor("Jane Austen");

		// Assert
		fluent.AssertCalls(
			c => FluentQueryHelper.AssertWhere<Book, string>(c, x => x.Author, Compare.Equal, "Jane Austen"),
			c => FluentQueryHelper.AssertSort<Book, string>(c, x => x.Title, SortOrder.Ascending),
			_ => { } // QueryAsync
		);
	}
}
```

There must be one check for every call, including the last one that runs the query. Use `_ => { }` for a call you don't need to check.

| Method | Checks a call to |
| --- | --- |
| `AssertWhere` | `Where` |
| `AssertWhereIn`, `AssertWhereNotIn` | `WhereIn`, `WhereNotIn` |
| `AssertSort` | `Sort` |
| `AssertExecute` | `ExecuteAsync` |

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Testing)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
