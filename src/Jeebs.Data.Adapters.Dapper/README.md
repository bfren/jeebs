# Jeebs.Data.Adapters.Dapper

Runs Jeebs database queries using [Dapper](https://github.com/DapperLib/Dapper).

## Install

```bash
dotnet add package Jeebs.Data.Adapters.Dapper --prerelease
```

You need it with the MySQL, SQLite and SQL Server clients. The PostgreSQL client already includes it, and rqlite doesn't use it.

## Usage

Give `DapperAdapter` as the third type when you register your database. [Jeebs.Data.Common](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Common) shows how to write `LibraryDb`:

```csharp
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Data.Clients.Sqlite;
using Jeebs.Data.Common;

services.AddData<LibraryDb, SqliteDbClient, DapperAdapter>();
```

## Store other types

Type handlers tell Dapper how to store types it doesn't know. Add the ones you need in the constructor of your database class:

```csharp
client.TypeMap(m =>
{
	m.AddIdTypeHandlers();              // strongly typed IDs
	m.AddGuidTypeHandler();             // Guid
	m.AddJsonTypeHandler<Address>();    // any type, stored as JSON
	m.AddListTypeHandlers<string>();    // lists and arrays, stored as JSON
});
```

`AddIdTypeHandlers()` is needed by any database with strongly typed IDs, which includes every repository.

Dapper keeps one set of handlers for the whole app, so they apply to every database in it. Avoid `ResetTypeHandlers()`, which removes them all.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Adapters.Dapper)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
