# Jeebs.Data.Clients.Rqlite

Connects Jeebs data access to [rqlite](https://rqlite.io), a database that runs SQLite on several servers at once and is used over HTTP.

## Install

```bash
dotnet add package Jeebs.Data.Clients.Rqlite --prerelease
```

It doesn't use ADO.NET, so it differs from the other clients: there is no `Jeebs.Data.Common`, no adapter and no `DoWorkAsync`.

## Usage

The address of the server goes in `appsettings.json`, where the [Rqlite](https://github.com/bfren/rqlite) client library reads it. `main` is a name you choose:

```json
{
  "Rqlite": {
    "Clients": {
      "main": {
        "BaseAddress": "http://localhost:4001"
      }
    }
  }
}
```

You also need a connection in `jeebsconfig.json`, which uses that name as its connection string:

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
          "connectionString": "main"
        }
      }
    }
  }
}
```

Your database class inherits from `RqliteDb`. The entity, ID and table are the same as for any other database: see [Jeebs.Data](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data).

```csharp
using Jeebs.Config.Db;
using Jeebs.Data;
using Jeebs.Data.Clients.Rqlite;
using Jeebs.Data.Map;
using Jeebs.Data.Repository;
using Jeebs.Logging;
using Microsoft.Extensions.Options;
using Rqlite.Client;
using Wrap.Json;

public sealed class LibraryDb : RqliteDb
{
	public LibraryDb(IRqliteClientFactory factory, IDbClient client, IOptions<DbConfig> config, ILog<LibraryDb> log) :
		base(factory, client, config, log, "library")
	{
		// Lets the client read and write IDs such as BookId
		factory.JsonOptions.Converters.AddWrapConverters();

		Map<Book>.To<BookTable>();
	}
}

public sealed class BookRepository(LibraryDb db, ILog<BookRepository> log) :
	Repository<Book, BookId>(db, log);
```

Register them, with the rqlite client itself:

```csharp
using Jeebs.Data;
using Jeebs.Data.Clients.Rqlite;
using Microsoft.Extensions.DependencyInjection;
using Rqlite.Client;

services.AddRqlite();
services.AddData<LibraryDb, RqliteDbClient>();
services.AddTransient<BookRepository>();
```

## Good to know

- In your own SQL, parameters start with a colon: `WHERE book_id = :id`.
- To run several commands in one transaction, use `ExecuteAsync(true, ...)` on `RqliteDb`, with each command and its parameters.
- `ExecuteAsync` returns `false` if no rows changed, and that includes commands such as `CREATE TABLE`.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.Rqlite)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
