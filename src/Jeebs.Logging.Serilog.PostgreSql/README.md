# Jeebs.Logging.Serilog.PostgreSql

Sends the logs from [Npgsql](https://www.npgsql.org), the PostgreSQL driver for .NET, to Serilog with the rest of your app's logs.

## Install

```bash
dotnet add package Jeebs.Logging.Serilog.PostgreSql --prerelease
```

## Usage

There is no code to write: in an app that uses [Jeebs.Logging.Serilog](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog), which includes every [Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps) app, installing the package turns it on.

**Query parameter values are logged too**, and they can include personal data or secrets. Use the levels below to keep commands out of logs that other people can read.

## Choose what is logged

Npgsql logs a lot at lower levels. Set a level for each part of it in `jeebsconfig.json`:

```json
{
  "jeebs": {
    "app": {
      "name": "My App"
    },
    "logging": {
      "minimum": "Debug",
      "overrides": {
        "Npgsql.Command": "Warning",
        "Npgsql.Connection": "Warning",
        "Npgsql.Transaction": "Warning"
      }
    }
  }
}
```

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog.PostgreSql)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
