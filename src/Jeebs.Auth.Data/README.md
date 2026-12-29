# Jeebs.Auth.Data

Stores users and roles in a database: creating users, checking passwords, changing passwords and assigning roles.

## Install

```bash
dotnet add package Jeebs.Auth.Data --prerelease
```

You also need the auth client for your database, which brings this package with it:

- [Jeebs.Auth.Data.Clients.MySql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.MySql)
- [Jeebs.Auth.Data.Clients.PostgreSql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.PostgreSql)
- [Jeebs.Auth.Data.Clients.Sqlite](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.Sqlite), which doesn't work yet

To let users sign in to an MVC site, use [Jeebs.Mvc.Auth](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc.Auth), which registers all of this for you.

## Usage

Once it is registered, as the clients' READMEs show, create or update the tables when your app starts:

```csharp
using Jeebs.Auth.Data;
using Microsoft.Extensions.DependencyInjection;

services.GetRequiredService<IAuthDb>().MigrateToLatest();
```

Then use `IAuthDataProvider`. This creates a user with a role:

```csharp
using Wrap.Linq;

var userId = await (
	from user in auth.User.CreateAsync("ben@example.com", "a long password", "Ben")
	from role in auth.Role.CreateAsync("Admin")
	from _ in auth.UserRole.CreateAsync(user, role)
	select user
);
```

And this checks a password:

```csharp
using Wrap.Extensions;

var valid = await auth.ValidateUserAsync("ben@example.com", "a long password").UnwrapOrAsync(false);
```

## Configuration

The auth tables use the connection named in `jeebs:db:authentication`, or the default connection if that isn't set.

## Good to know

- Email addresses are stored and looked up in lower case, without spaces at either end.
- Only a hash of each password is stored, made with [Jeebs.Cryptography](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Cryptography).
- A disabled user can't be validated or change their password.
- There is no limit on failed attempts to sign in, so add one, such as ASP.NET Core rate limiting.
- Auth queries are never cached.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
