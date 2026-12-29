# Jeebs.Data.Clients.SqlServer

Connects Jeebs data access to Microsoft SQL Server, using [Microsoft.Data.SqlClient](https://github.com/dotnet/SqlClient).

## Install

```bash
dotnet add package Jeebs.Data.Clients.SqlServer --prerelease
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
          "connectionString": "Server=localhost;Database=library;User ID=app;Password=your-password"
        }
      }
    }
  }
}
```

Install [Jeebs.Data.Adapters.Dapper](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Adapters.Dapper) too, and register your database with both:

```csharp
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Data.Clients.SqlServer;
using Jeebs.Data.Common;

services.AddData<LibraryDb, SqlServerDbClient, DapperAdapter>();
```

[Jeebs.Data.Common](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Common) shows how to write `LibraryDb`, and how to use it.

There is no SQL Server client for Jeebs authentication: use MySQL or PostgreSQL for that.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.SqlServer)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
