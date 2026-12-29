# Jeebs.Apps.Web

Starts an ASP.NET Core app - MVC, Razor Pages, API or minimal API - with configuration, dependency injection, logging and the usual middleware already set up.

## Install

```bash
dotnet add package Jeebs.Apps.Web --prerelease
```

It builds on [Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps), which explains the configuration files. For controllers, alerts and tag helpers, add [Jeebs.Mvc](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc).

## Choose an app type

| Type | Use it for |
| --- | --- |
| `WebApp` | The basics: request logging, error handling and HSTS |
| `MvcApp` | Controllers with views, plus static files, compression, response caching and redirections |
| `RazorApp` | Razor Pages instead of controllers, with everything else in `MvcApp` |
| `ApiApp` | Controllers without views. It leaves out static files, cookie policy and redirections |

The simplest `Program.cs` is one line:

```csharp
Jeebs.Apps.Web.MvcApp.Run(args);
```

## Minimal API

```csharp
var (app, log) = Jeebs.Apps.Web.ApiApp.CreateMinimal(args);

app.MapGet("/", () => "Hello, world!");

app.Run();
```

## Customise an app

Inherit from an app type, and override the methods you need:

```csharp
using Jeebs.Apps.Web;

public sealed class MyApp : MvcApp
{
	// false turns off HSTS, for example when a reverse proxy adds it
	public MyApp() : base(false) =>
		EnableSession = true;

	public override void ConfigureServices(HostBuilderContext ctx, IServiceCollection services)
	{
		base.ConfigureServices(ctx, services);
		services.AddTransient<Greeter>();
	}
}
```

Then run it from `Program.cs`:

```csharp
using Jeebs.Apps.Web;

MvcApp.Run<MyApp>(args);
```

## Configuration

Redirections and Google site verification are optional settings in `jeebsconfig.json`:

```json
{
  "jeebs": {
    "app": {
      "name": "My Site"
    },
    "web": {
      "redirections": {
        "/old-page": "/new-page"
      },
      "verification": {
        "google": "0123456789abcdef"
      }
    }
  }
}
```

## Good to know

- There is no redirect from HTTP to HTTPS: leave that to the web server or reverse proxy.
- Outside development, MVC and Razor apps send errors to `/Error` and `/Error/{code}`, so add a page for them. `ErrorController` in [Jeebs.Mvc](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc) does this for MVC.
- URLs are lower case with a trailing slash. Set `LowercaseUrls` or `AppendTrailingSlash` to `false` in your app's constructor to change that.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps.Web)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
