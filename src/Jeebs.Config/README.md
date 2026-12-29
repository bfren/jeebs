# Jeebs.Config

Checks a Jeebs configuration file, `jeebsconfig.json`, against the [Jeebs config schema](https://github.com/bfren/schemas), which is built into the package.

## Install

```bash
dotnet add package Jeebs.Config --prerelease
```

You rarely need to install it yourself: [Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps) uses it to check `jeebsconfig.json` when an app starts. The classes that hold the settings are in the [Jeebs](https://github.com/bfren/jeebs/tree/main/src/Jeebs) package.

## Usage

`Validate` returns `true` if the file is valid. It throws `ConfigSchemaValidationFailedException`, listing every error, if it isn't, and `FileNotFoundException` if there is no file.

```csharp
using Jeebs.Config;

ConfigValidator.Validate("jeebsconfig.json");
```

## The configuration file

Everything goes inside `jeebs`, and only `app` and its `name` are required. Add `$schema` to get suggestions and checking in your editor.

```json
{
  "$schema": "https://schemas.bfren.dev/jeebs/application/config/2026-11.json",
  "jeebs": {
    "app": {
      "name": "My App",
      "suite": "My Suite"
    },
    "logging": {
      "minimum": "Information"
    }
  }
}
```

| Section | Settings for |
| --- | --- |
| `app` | The app's name, suite and version |
| `azure` | Loading more settings from Azure Key Vault |
| `db` | Database connections and query caching |
| `logging` | Minimum log levels, and where to send logs |
| `services` | The console, Seq and Slack |
| `web` | Authentication, redirections and Google site verification |
| `wp` | WordPress instances |

The schema doesn't allow unknown settings, so a misspelt name is reported as an error.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Config)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
