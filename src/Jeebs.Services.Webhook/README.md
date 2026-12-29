# Jeebs.Services.Webhook

The base for drivers that send messages to a webhook, as JSON in an HTTP POST.

## Install

```bash
dotnet add package Jeebs.Services.Webhook --prerelease
```

To send messages to Slack, use [Jeebs.Services.Drivers.Webhook.Slack](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Webhook.Slack). Install this package to write a driver for something else.

## Write a webhook driver

Inherit from `WebhookDriver<TConfig, TMessage>`, and turn the standard message into the one your service expects. This example sends a simple message to a webhook whose address is in the Slack settings:

```csharp
using Jeebs.Config;
using Jeebs.Config.Services.Slack;
using Jeebs.Logging;
using Jeebs.Services;
using Jeebs.Services.Webhook;
using Microsoft.Extensions.Options;

public sealed record class SimpleMessage(string Text);

public sealed class SimpleArgs(IHttpClientFactory factory, ILog<SimpleArgs> log, IOptions<JeebsConfig> config) :
	WebhookDriverArgs<SlackConfig>(factory, log, config, c => c.Slack);

public sealed class SimpleDriver(SimpleArgs args) :
	WebhookDriver<SlackConfig, SimpleMessage>("alerts", args)
{
	public override void Send(IWebhookMessage message) =>
		Send(new SimpleMessage($"{message.Level}: {message.Content}"));
}
```

Register it with `AddDrivers()`, from [Jeebs.Services](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services). Add `INotificationListener` to the class to send it every notification as well.

## Good to know

Messages are sent in the background, so `Send` returns at once and doesn't report whether the message arrived. If it didn't, the reason is logged, without the webhook's address because that is a secret.

.NET logs the address of every HTTP request, so messages are sent with an HTTP client that has no loggers. [Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps) registers it for you. If your app doesn't use Jeebs.Apps, or overrides `ConfigureServices` without calling the base method, register it yourself, or the address will be logged:

```csharp
using Jeebs.Config.Services;
using Microsoft.Extensions.DependencyInjection;

services.AddHttpClient(ServicesConfig.WebhookHttpClient).RemoveAllLoggers();
```

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Webhook)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
