# Jeebs.Data.Clients.Sqlite

Connects Jeebs data access to SQLite, using [System.Data.SQLite](https://system.data.sqlite.org).

## Install

```bash
dotnet add package Jeebs.Data.Clients.Sqlite --prerelease
```

## Usage

Add the connection to `jeebsconfig.json`:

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

Install [Jeebs.Data.Adapters.Dapper](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Adapters.Dapper) too, and register your database with both:

```csharp
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Data.Clients.Sqlite;
using Jeebs.Data.Common;

services.AddData<LibraryDb, SqliteDbClient, DapperAdapter>();
```

[Jeebs.Data.Common](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Common) has a complete SQLite example, from creating the table to reading from it.

## Good to know

- Each query opens its own connection, so an in-memory database (`:memory:`) is empty again every time. Use a file.
- To see what SQLite is doing, add [Jeebs.Logging.Serilog.Sqlite](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog.Sqlite).

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.Sqlite)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
