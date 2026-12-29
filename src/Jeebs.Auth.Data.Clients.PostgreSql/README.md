# Jeebs.Auth.Data.Clients.PostgreSql

Stores Jeebs users and roles in PostgreSQL, and creates the tables for them.

## Install

```bash
dotnet add package Jeebs.Auth.Data.Clients.PostgreSql --prerelease
```

## Usage

If you use [Jeebs.Mvc.Auth](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc.Auth), follow its README: it registers the client for you. Otherwise, register it yourself:

```csharp
using Jeebs.Auth.Data;
using Jeebs.Auth.Data.Clients.PostgreSql;

services.AddAuthData<PostgreSqlDbClient>(useAuthDbClientAsMain: true);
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

- The tables are in a schema called `auth`, which is created for you.
- `IAuthDbClient.Nuke` **deletes all the auth tables and everything in them**. It is only for testing.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.PostgreSql)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
