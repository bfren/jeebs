# Jeebs.Data.Common

Database access for Jeebs using ADO.NET: database classes, repositories, units of work and query caching.

## Install

```bash
dotnet add package Jeebs.Data.Common --prerelease
```

You also need a client for your database. [Jeebs.Data](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data) lists them, and each one brings this package with it. This guide uses SQLite, but only the client's name changes for the others.

## From a table to a repository

**1. Install** a client and the Dapper adapter:

```bash
dotnet add package Jeebs.Apps --prerelease
dotnet add package Jeebs.Data.Clients.Sqlite --prerelease
dotnet add package Jeebs.Data.Adapters.Dapper --prerelease
```

**2. Add the connection** to `jeebsconfig.json`. If it holds a password, use `jeebsconfig-secrets.json`, kept out of source control:

```json
{
  "jeebs": {
    "app": {
      "name": "Library"
    },
    "db": {
      "default": "library",
      "connections": {
        "library": {
          "connectionString": "Data Source=library.db"
        }
      }
    }
  }
}
```

**3. Describe the data**, with an ID, an entity, a table, a database and a repository:

```csharp
using Jeebs.Config.Db;
using Jeebs.Data.Attributes;
using Jeebs.Data.Common;
using Jeebs.Data.Map;
using Jeebs.Logging;
using Microsoft.Extensions.Options;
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

public sealed class LibraryDb : Db
{
	public LibraryDb(IDbClient client, IOptions<DbConfig> config, ILog<LibraryDb> log) :
		base(client, config, log, "library")
	{
		Map<Book>.To<BookTable>();

		// Lets Dapper read and write IDs such as BookId
		client.TypeMap(m => m.AddIdTypeHandlers());
	}
}

public sealed class BookRepository(LibraryDb db, ILog<BookRepository> log) :
	Repository<Book, BookId>(db, log);
```

**4. Register and use them:**

```csharp
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Data.Clients.Sqlite;
using Jeebs.Data.Common;
using Jeebs.Data.Enums;
using Microsoft.Extensions.DependencyInjection;
using Wrap.Extensions;

var (app, log) = Jeebs.Apps.Host.Create(args, (_, services) =>
{
	services.AddData<LibraryDb, SqliteDbClient, DapperAdapter>();
	services.AddTransient<BookRepository>();
});

var db = app.Services.GetRequiredService<LibraryDb>();
await db.ExecuteAsync(
	"CREATE TABLE IF NOT EXISTS books (book_id INTEGER PRIMARY KEY, book_title TEXT, book_author TEXT)", null
);

var books = app.Services.GetRequiredService<BookRepository>();
await books.CreateAsync(new Book { Title = "Emma", Author = "Jane Austen" });

await books.Fluent()
	.Where(x => x.Author, Compare.Equal, "Jane Austen")
	.QueryAsync<Book>()
	.AuditAsync(
		fOk: found => log.Inf("Found {Count} book(s).", found.Count()),
		fFail: log.Failure
	);
```

Every method returns a `Result<T>` from [Wrap](https://github.com/bfren/wrap), so a database error is a failure, not an exception.

## Do several things together

`DoWorkAsync` runs queries in one transaction. It commits if the function returns a success, and rolls back if it returns a failure or throws. Pass `unitOfWork` to every query, or that query won't be part of it:

```csharp
using Wrap.Extensions;

var result = await db.DoWorkAsync(unitOfWork =>
	books.CreateAsync(new Book { Title = "Persuasion", Author = "Jane Austen" }, unitOfWork)
		.BindAsync(_ => books.CreateAsync(new Book { Title = "Middlemarch", Author = "George Eliot" }, unitOfWork))
);
```

## Cache queries

Call `AddDataQueryCache()` **after** `AddData()`, and set how long to keep results with `jeebs:db:queryCacheSeconds`. Reads in a unit of work aren't cached once something has been written in it.

```csharp
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Data.Clients.Sqlite;
using Jeebs.Data.Common;

services.AddData<LibraryDb, SqliteDbClient, DapperAdapter>();
services.AddDataQueryCache();
```

Changing data doesn't clear the cache, so a query can return old results until the time is up.

Properties marked `[JsonIgnore]` are stored in the cache with the rest of the model, so anyone who can read the cache can read them.

Queries aren't cached if their parameters are Dapper's `DynamicParameters`, include a `Jsonb`, `DbString` or table-valued parameter, or can't be turned into JSON.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Common)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
