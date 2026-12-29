# Jeebs.Logging.Serilog

Connects Jeebs logging to [Serilog](https://serilog.net), and sends logs to the console, [Seq](https://datalust.co/seq) or Slack using settings in `jeebsconfig.json`.

## Install

```bash
dotnet add package Jeebs.Logging.Serilog --prerelease
```

[Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps) and [Jeebs.Apps.Web](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps.Web) already include and set up this package, so in those apps you only need the settings.

## Configuration

A provider's name has two parts: the type of service, and the name of its settings under `services`. So `seq.live` uses `jeebs:services:seq:live`.

```json
{
  "jeebs": {
    "app": {
      "name": "My App"
    },
    "logging": {
      "minimum": "Debug",
      "overrides": {
        "Microsoft": "Warning"
      },
      "providers": {
        "console.local": {
          "enabled": true
        },
        "seq.live": {
          "enabled": true,
          "minimum": "Information"
        }
      }
    },
    "services": {
      "console": {
        "local": {}
      },
      "seq": {
        "live": {
          "server": "https://seq.example.com",
          "apiKey": "your-api-key"
        }
      }
    }
  }
}
```

- **Levels** are `Verbose`, `Debug`, `Information`, `Warning`, `Error` and `Fatal`.
- **`overrides`** sets the level for sources whose names start with the given text. It can only make them quieter than `minimum`, not louder.
- **A provider's `minimum`** works for Seq and Slack. The console always uses the main `minimum`.
- **Seq** needs an `https` address and an API key.
- **With no provider enabled**, logs go to the console.
- **MySqlConnector and System.Data.SQLite** only log warnings and errors, unless `overrides` sets a level for them.

## Without Jeebs.Apps

Load the settings into a Serilog configuration yourself:

```csharp
using Jeebs.Config;
using Jeebs.Logging.Serilog;
using Serilog;

var config = new JeebsConfig();
var serilog = new LoggerConfiguration();
serilog.LoadFromJeebsConfig(config);
Log.Logger = serilog.CreateLogger();

var log = new SerilogLogger();
log.Inf("Hello, {Name}!", "Ben");
```

## Add your own

- **A place to send logs:** implement `ILoggingProvider`.
- **A library with its own logging:** implement `ILoggingConnector`, as [Jeebs.Logging.Serilog.PostgreSql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog.PostgreSql) and [Jeebs.Logging.Serilog.Sqlite](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog.Sqlite) do.

Both are found automatically, and need a constructor with no parameters.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
