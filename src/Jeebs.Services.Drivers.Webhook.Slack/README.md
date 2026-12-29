# Jeebs.Services.Drivers.Webhook.Slack

Sends messages and notifications from your app to [Slack](https://slack.com), using an incoming webhook.

## Install

```bash
dotnet add package Jeebs.Services.Drivers.Webhook.Slack --prerelease
```

To send your app's logs to Slack instead, use the Slack provider in [Jeebs.Logging.Serilog](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog).

## Usage

Create an incoming webhook in Slack, and add its address to your settings. It is a secret, so the best place is `jeebsconfig-secrets.json`, kept out of source control. `alerts` is a name you choose:

```json
{
  "jeebs": {
    "app": {
      "name": "My App"
    },
    "services": {
      "slack": {
        "alerts": {
          "webhook": "https://hooks.slack.com/services/..."
        }
      }
    }
  }
}
```

Create a driver with the same name. `INotificationListener` is optional, and makes the driver send every notification:

```csharp
using Jeebs.Services.Drivers.Webhook.Slack;
using Jeebs.Services.Notify;

public sealed class SlackAlerts(SlackWebhookDriverArgs args) :
	SlackWebhookDriver("alerts", args), INotificationListener;
```

Register it with `AddDrivers()`, and send a message:

```csharp
using Jeebs.Services;
using Jeebs.Services.Notify;
using Microsoft.Extensions.DependencyInjection;

var (app, log) = Jeebs.Apps.Host.Create(args, (_, services) => services.AddDrivers());

var slack = app.Services.GetRequiredService<SlackAlerts>();
slack.Send("The backup has finished.");
slack.Send("The disk is nearly full.", NotificationLevel.Warning);
```

This example starts the app with [Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps), which registers the log, settings and HTTP client the driver needs.

## Good to know

- Each message has the app's name as its heading. Warnings and errors also show an image, loaded from `bfren.dev`.
- Messages are sent in the background. If one can't be sent, the reason is logged.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Webhook.Slack)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
