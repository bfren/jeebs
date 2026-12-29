# Jeebs.Services

The base for Jeebs service drivers, which connect an app to an outside service using settings from `jeebsconfig.json`, and for sending notifications through them.

## Install

```bash
dotnet add package Jeebs.Services --prerelease
```

Most apps get this package with a driver, such as [Jeebs.Services.Drivers.Webhook.Slack](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Webhook.Slack). Install it yourself to write a new kind of driver.

## Notifications

`AddDrivers()` finds and registers every driver in the app. If any of them implements `INotificationListener`, it also registers `INotifier`, which sends a message to all of them:

```csharp
using Jeebs.Services;
using Jeebs.Services.Notify;
using Microsoft.Extensions.DependencyInjection;

var (app, log) = Jeebs.Apps.Host.Create(args, (_, services) => services.AddDrivers());

var notifier = app.Services.GetRequiredService<INotifier>();
notifier.Send("The backup has finished.");
notifier.Send("The disk is nearly full.", NotificationLevel.Warning);
```

Notifications ignore the app's log levels, so they are always sent.

This example starts the app with [Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps), which registers the log and configuration that drivers need.

## Write a driver

Inherit from `Driver<TConfig>` and `DriverArgs<TConfig>`, where `TConfig` is the type of settings the service uses. The name you give the driver is the name of its settings: a driver for Seq called `live` uses `jeebs:services:seq:live`. Creating the driver throws an exception if those settings are missing or invalid.

```csharp
using Jeebs.Config;
using Jeebs.Config.Services.Seq;
using Jeebs.Logging;
using Jeebs.Services;
using Microsoft.Extensions.Options;

public sealed class SeqArgs(ILog<SeqArgs> log, IOptions<JeebsConfig> config) :
	DriverArgs<SeqConfig>(log, config, c => c.Seq);

public sealed class SeqDriver(SeqArgs args) : Driver<SeqConfig>("live", args)
{
	public string Server =>
		ServiceConfig.Server;
}
```

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
