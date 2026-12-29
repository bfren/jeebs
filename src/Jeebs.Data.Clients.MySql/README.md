# Jeebs.Data.Clients.MySql

Connects Jeebs data access to MySQL and MariaDB, using [MySqlConnector](https://mysqlconnector.net).

## Install

```bash
dotnet add package Jeebs.Data.Clients.MySql --prerelease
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
using Jeebs.Data.Clients.MySql;
using Jeebs.Data.Common;

services.AddData<LibraryDb, MySqlDbClient, DapperAdapter>();
```

[Jeebs.Data.Common](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Common) shows how to write `LibraryDb`, and how to use it.

## Logging

MySqlConnector logs through your app's `ILoggerFactory`, so it needs no extra package. In a Jeebs app only warnings and errors are logged, unless `jeebs:logging:overrides` sets a level for `MySqlConnector`.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.MySql)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
