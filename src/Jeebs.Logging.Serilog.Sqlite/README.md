# Jeebs.Logging.Serilog.Sqlite

Sends the logs from [System.Data.SQLite](https://system.data.sqlite.org) to Serilog with the rest of your app's logs.

## Install

```bash
dotnet add package Jeebs.Logging.Serilog.Sqlite --prerelease
```

## Usage

There is no code to write: in an app that uses [Jeebs.Logging.Serilog](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog), which includes every [Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps) app, installing the package turns it on.

Only warnings and errors are logged at first. To see connections opening and the SQL that is run, set the level to `Debug` in `jeebsconfig.json`:

```json
{
  "jeebs": {
    "app": {
      "name": "My App"
    },
    "logging": {
      "minimum": "Debug",
      "overrides": {
        "System.Data.SQLite": "Debug"
      }
    }
  }
}
```

SQL is logged with the names of its parameters, but not their values. Connection strings are never logged.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog.Sqlite)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
