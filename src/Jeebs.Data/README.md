# Jeebs.Data

The shared parts of Jeebs data access: mapping classes to tables, building queries, and repositories that create, retrieve, update and delete.

## Install

```bash
dotnet add package Jeebs.Data --prerelease
```

You rarely install it yourself, because a database client brings it in. This table shows what to install for each database:

| Database | Install |
| --- | --- |
| MySQL or MariaDB | [Jeebs.Data.Clients.MySql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.MySql) and [Jeebs.Data.Adapters.Dapper](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Adapters.Dapper) |
| PostgreSQL | [Jeebs.Data.Clients.PostgreSql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.PostgreSql) |
| SQLite | [Jeebs.Data.Clients.Sqlite](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.Sqlite) and [Jeebs.Data.Adapters.Dapper](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Adapters.Dapper) |
| SQL Server | [Jeebs.Data.Clients.SqlServer](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.SqlServer) and [Jeebs.Data.Adapters.Dapper](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Adapters.Dapper) |
| rqlite | [Jeebs.Data.Clients.Rqlite](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.Rqlite) |

All except rqlite also use [Jeebs.Data.Common](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Common), whose README is the place to start: it goes from a table to a working repository.

## Map a class to a table

An entity is a record with a strongly typed ID. A table is a class that gives the name of each column. The two are matched by property name, so `Author` in one is `Author` in the other:

```csharp
using Jeebs.Data.Attributes;
using Jeebs.Data.Map;
using Wrap;
using Wrap.Ids;

public sealed record class BookId : LongId<BookId>;

public sealed record class Book : WithId<BookId, long>
{
	public string Title { get; init; } = string.Empty;
	public string Author { get; init; } = string.Empty;
}

public sealed record class BookTable() : Table("books")
{
	[Id]
	public string Id => "book_id";
	public string Title => "book_title";
	public string Author => "book_author";
}
```

Connect them once, usually in the constructor of your database class:

```csharp
using Jeebs.Data.Map;

Map<Book>.To<BookTable>();
```

These attributes, on the table's properties, change how a column is used:

| Attribute | Effect |
| --- | --- |
| `[Id]` | Marks the ID column. Every table needs one |
| `[Version]` | Marks a version number, for an entity that implements `IWithVersion`. An update only works if the version hasn't changed since the entity was read |
| `[Computed]`, `[Readonly]` | The column is read, but never written to |

Put `[Ignore]` on an entity's property to leave it out of queries.

## Query

`Fluent()` on a repository builds a query for one table. It needs at least one `Where`, so you can't read a whole table by accident:

```csharp
using Jeebs.Data.Enums;

var books = await repository.Fluent()
	.Where(x => x.Author, Compare.Equal, "Jane Austen")
	.Sort(x => x.Title, SortOrder.Ascending)
	.Maximum(10)
	.QueryAsync<Book>();
```

To join tables, use the query builder on the database:

```csharp
using Jeebs.Data.Enums;

var books = await db.QueryAsync<Book>(builder => builder
	.From<BookTable>()
	.Where<BookTable>(t => t.Author, Compare.Equal, "Jane Austen")
	.SortBy<BookTable>(t => t.Title)
);
```

Add `Join` for another table. Pass a page number as the first argument to get a paged list. For anything more complex, `QueryAsync` and `ExecuteAsync` also take your own SQL.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
