# Jeebs.Mvc.Auth

Adds users, roles and signing in to ASP.NET Core MVC apps, using cookies or JSON Web Tokens (JWTs).

## Install

```bash
dotnet add package Jeebs.Mvc.Auth --prerelease
```

It includes [Jeebs.Mvc](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc). Users are stored with [Jeebs.Auth.Data](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data), so you also need its client for your database. This guide uses MySQL.

## Sign in with a cookie

**1. Install** the client and the Dapper adapter:

```bash
dotnet add package Jeebs.Auth.Data.Clients.MySql --prerelease
dotnet add package Jeebs.Data.Adapters.Dapper --prerelease
```

**2. Turn on auth** in `jeebsconfig.json`. The connection string holds a password, so the best place for it is `jeebsconfig-secrets.json`, kept out of source control:

```json
{
  "jeebs": {
    "app": {
      "name": "My Site"
    },
    "db": {
      "default": "site",
      "connections": {
        "site": {
          "connectionString": "Server=localhost;Database=site;User ID=app;Password=your-password"
        }
      }
    },
    "web": {
      "auth": {
        "enabled": true,
        "scheme": "cookies"
      }
    }
  }
}
```

**3. Set up the app.** `Ready` runs just before the app starts, so it is a good place to create or update the auth tables:

```csharp
using Jeebs.Apps.Web;
using Jeebs.Auth.Data;
using Jeebs.Auth.Data.Clients.MySql;
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Logging;
using Jeebs.Mvc.Auth;

public sealed class MyApp : MvcApp
{
	public override void ConfigureServices(HostBuilderContext ctx, IServiceCollection services)
	{
		base.ConfigureServices(ctx, services);
		services.AddAuthentication(ctx.Configuration)
			.WithData<MySqlDbClient, DapperAdapter>(useAuthDbClientAsMain: true);
	}

	protected override void ConfigureAuth(WebApplication app, IConfiguration config)
	{
		// This must come before authorisation, which the base method adds
		app.UseAuthentication();
		base.ConfigureAuth(app, config);
	}

	public override void Ready(IServiceProvider services, ILog log)
	{
		base.Ready(services, log);
		services.GetRequiredService<IAuthDb>().MigrateToLatest();
	}
}
```

**4. Add a controller** called `AuthController`. The actions come with it:

```csharp
using Jeebs.Auth.Data;
using Jeebs.Logging;

public sealed class AuthController(AuthDataProvider auth, ILog<AuthController> log) :
	Jeebs.Mvc.Auth.Controllers.AuthController(auth, log);
```

**5. Add the views**, which don't come with it:

| View | Model |
| --- | --- |
| `Views/Auth/SignIn.cshtml` | `SignInModel`: a form that posts `Email`, `Password` and `RememberMe` |
| `Views/Auth/Denied.cshtml` | `DeniedModel` |

The sign-in form needs `<alerts />`, to show a wrong password, and `@Html.AntiForgeryToken()`. Signing out must also be a form that posts, with the same token, not a link.

When signing in or out works, the response is JSON, not a redirect. The address to go to next is in `value`, so send both forms with JavaScript that reads it and goes there. A wrong password shows the sign-in view again.

[Jeebs.Auth.Data](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data) shows how to create your first user.

## Protect a page

Use `[Authorize]` or `[Authorize(Roles = "Admin")]` as usual. To find out who is signed in, use the extension methods on `User`:

```csharp
using Jeebs.Mvc.Auth;

var id = user.GetUserId(); // None if nobody is signed in
var isSuper = user.IsSuper();
```

## Use tokens

Set `scheme` to `jwt`, and add the token settings. The signing key is a secret, so keep it in `jeebsconfig-secrets.json`:

```json
{
  "jeebs": {
    "app": {
      "name": "My API"
    },
    "web": {
      "auth": {
        "enabled": true,
        "scheme": "jwt",
        "jwt": {
          "signingKey": "replace-this-with-a-generated-signing-key",
          "issuer": "https://example.com",
          "audience": "https://example.com"
        }
      }
    }
  }
}
```

`[Authorize]` then needs an `Authorization: Bearer` header with a token from [Jeebs.Auth.Jwt](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Jwt). Without a valid token the answer is 401, and without the role that `[Authorize(Roles = "Admin")]` asks for it is 403.

### Use cookies and tokens together

Keep `scheme` as `cookies`, add the `jwt` settings above, and call `WithJwt()`:

```csharp
services.AddAuthentication(ctx.Configuration)
	.WithData<MySqlDbClient, DapperAdapter>(useAuthDbClientAsMain: true)
	.WithJwt();
```

`[Authorize]` still means signed in with a cookie. For an action that needs a token instead, use `[Authorize(Policy = "Token")]`.

## Good to know

- A signed-in user who is disabled or deleted is signed out at their next request. This is for cookies: a token works until it expires.
- A user who is given or loses super permission is also signed out of their cookie at their next request. A change to their roles takes effect the next time they sign in.
- Changing a password doesn't sign the user out of their other devices.
- There is no limit on failed attempts to sign in, so add one, such as ASP.NET Core rate limiting.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc.Auth)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
