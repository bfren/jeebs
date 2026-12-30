# Jeebs.Auth.Data.Clients.MySql

Stores Jeebs users and roles in MySQL or MariaDB, and creates the tables for them.

## Install

```bash
dotnet add package Jeebs.Auth.Data.Clients.MySql --prerelease
```

## Usage

If you use [Jeebs.Mvc.Auth](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc.Auth), follow its README: it registers the client for you. Otherwise, register it yourself:

```csharp
using Jeebs.Auth.Data;
using Jeebs.Auth.Data.Clients.MySql;
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Data.Common;
using Microsoft.Extensions.DependencyInjection;

services.AddTransient<IAdapter, DapperAdapter>();
services.AddAuthData<MySqlDbClient>(useAuthDbClientAsMain: true);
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
- The table names start with `auth.`, such as `auth.user`, in the database you connect to. They are not in a separate database.
- The last sign-in time is saved as UTC, whatever the server's time zone. `IAuthDb` reads it as UTC, but if you read `user_last_signed_in` another way, your app must treat it as UTC itself.
- Dates you send through `IAuthDb` can't be local, such as `DateTime.Now`, or the query fails. Use `DateTime.UtcNow`.
- `IAuthDbClient.Nuke` **deletes all the auth tables and everything in them**. It is only for testing.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.MySql)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
