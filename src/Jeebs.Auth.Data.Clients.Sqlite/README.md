# Jeebs.Auth.Data.Clients.Sqlite

Stores Jeebs users and roles in SQLite, and creates the tables for them.

## Install

```bash
dotnet add package Jeebs.Auth.Data.Clients.Sqlite --prerelease
```

> **This package doesn't work yet.** It creates the tables, but its queries use the wrong table names, so creating a user or signing in fails. Use [MySQL](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.MySql) or [PostgreSQL](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.PostgreSql) for now.

## Usage

If you use [Jeebs.Mvc.Auth](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc.Auth), follow its README: it registers the client for you. Otherwise, register it yourself:

```csharp
using Jeebs.Auth.Data;
using Jeebs.Auth.Data.Clients.Sqlite;
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Data.Common;
using Microsoft.Extensions.DependencyInjection;

services.AddTransient<IAdapter, DapperAdapter>();
services.AddAuthData<SqliteDbClient>(useAuthDbClientAsMain: true);
```

`true` makes this the client for your app's main database too. Use `false` if you register that separately with `AddData`.

Then create or update the tables when your app starts:

```csharp
using Jeebs.Auth.Data;
using Microsoft.Extensions.DependencyInjection;

services.GetRequiredService<IAuthDb>().MigrateToLatest();
```

[Jeebs.Auth.Data](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data) shows how to create users and check passwords.

## Good to know

- Install [Jeebs.Data.Adapters.Dapper](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Adapters.Dapper) too, for `DapperAdapter`.
- The table names start with `auth.`, such as `auth.user`.
- `IAuthDbClient.Nuke` **deletes all the auth tables and everything in them**. It is only for testing.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.Sqlite)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
