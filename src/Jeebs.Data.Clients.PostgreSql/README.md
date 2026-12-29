# Jeebs.Data.Clients.PostgreSql

Connects Jeebs data access to PostgreSQL, using [Npgsql](https://www.npgsql.org) and [Dapper](https://github.com/DapperLib/Dapper).

## Install

```bash
dotnet add package Jeebs.Data.Clients.PostgreSql --prerelease
```

## Usage

Add the connection to your settings. It holds a password, so the best place is `jeebsconfig-secrets.json`, kept out of source control:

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
          "connectionString": "Host=localhost;Database=library;Username=app;Password=your-password"
        }
      }
    }
  }
}
```

Register your database. Dapper is built in to this client, so there is no adapter to add:

```csharp
using Jeebs.Data.Clients.PostgreSql;
using Jeebs.Data.Common;

services.AddData<LibraryDb, PostgreSqlDbClient>();
```

[Jeebs.Data.Common](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Common) shows how to write `LibraryDb`, and how to use it.

## Store JSON

Use `Jsonb.Create` to save an object in a `jsonb` column, which PostgreSQL can search inside:

```csharp
using Jeebs.Data.Clients.PostgreSql.Parameters;

var address = new Address("1 High Street", "London");
await db.ExecuteAsync(
	"INSERT INTO people (address) VALUES (@address);", new { address = Jsonb.Create(address) }
);
```

To read and write a type as `jsonb` everywhere, call `AddJsonTypeHandler<Address>()` in your database class: `client.TypeMap(m => m.AddJsonTypeHandler<Address>())`.

## Logging

To see what Npgsql is doing, add [Jeebs.Logging.Serilog.PostgreSql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog.PostgreSql).

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.PostgreSql)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
