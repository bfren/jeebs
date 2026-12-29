# Jeebs.Apps

Starts a .NET console app or background service with configuration, dependency injection and logging already set up.

## Install

```bash
dotnet add package Jeebs.Apps --prerelease
```

For web apps, use [Jeebs.Apps.Web](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps.Web).

## Console app

`Create` builds the host, and returns it with a log:

```csharp
var (app, log) = Jeebs.Apps.Host.Create(args);

log.Inf("Hello, {Name}!", "Ben");
```

To add your own services, pass a function that registers them:

```csharp
using Microsoft.Extensions.DependencyInjection;

var (app, log) = Jeebs.Apps.Host.Create(args, (ctx, services) =>
	services.AddTransient<Greeter>()
);

app.Services.GetRequiredService<Greeter>().Greet("Ben");
```

For more control, inherit from `Jeebs.Apps.App`, override the methods you need, and use `Host.Create<MyApp>(args)`.

## Background service

Put the work in a hosted service, and name it in a class that inherits from `ServiceApp<T>`:

```csharp
using Jeebs.Logging;
using Microsoft.Extensions.Hosting;

public sealed class MyApp : Jeebs.Apps.ServiceApp<Worker>;

public sealed class Worker(ILog<Worker> log) : BackgroundService
{
	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		while (!stoppingToken.IsCancellationRequested)
		{
			log.Inf("Working...");
			await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
		}
	}
}
```

Then run it from `Program.cs`:

```csharp
Jeebs.Apps.Host.Run<MyApp>(args);
```

## Configuration

As well as the usual .NET settings, these files are read from the app's content root if they exist. A later file overrides an earlier one:

1. `jeebsconfig.json`
2. `jeebsconfig-secrets.json`
3. `jeebsconfig.{Environment}.json`
4. `jeebsconfig-secrets.{Environment}.json`

Keep passwords and keys in the `-secrets` files, and keep those out of source control. If `jeebs:azure:keyVault` is set, settings are then loaded from Azure Key Vault too.

`jeebsconfig.json` is checked against a schema when the app starts, and an invalid file stops it. The other files aren't checked. See [Jeebs.Config](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Config) for what can go in it, and set your project to copy the files to the output folder.

## What is registered

- `ILog` and `ILog<T>`, using [Jeebs.Logging.Serilog](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog)
- the Jeebs configuration classes, as `IOptions<T>`
- `IHttpClientFactory`

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
