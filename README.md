# Jeebs

![Jeebs: rapid application development for .NET](https://raw.githubusercontent.com/bfren/jeebs/main/artwork/banner.png)

![GitHub release (latest SemVer including pre-releases)](https://img.shields.io/github/v/release/bfren/jeebs?include_prereleases&label=Version) ![Nuget](https://img.shields.io/nuget/dt/Jeebs?label=Downloads) ![GitHub](https://img.shields.io/github/license/bfren/jeebs?label=Licence)

[![Test](https://github.com/bfren/jeebs/actions/workflows/test.yml/badge.svg)](https://github.com/bfren/jeebs/actions/workflows/test.yml) ![Publish](https://github.com/bfren/jeebs/workflows/Publish/badge.svg)

[![Codacy Badge](https://app.codacy.com/project/badge/Grade/a21b1f1909dd44fbbdea712cddc76266)](https://www.codacy.com/gh/bfren/jeebs/dashboard)

Libraries for use in .NET Core projects for rapid application development.  The most basic ASP.NET app - with full Jeebs library support - begins like this:

```csharp
Jeebs.Apps.Web.WebApp.Run(args);
```

## Packages

Each package has its own page, with what it does, how to set it up and examples.

### Core

| Package | What it does |
| --- | --- |
| [Jeebs](https://github.com/bfren/jeebs/tree/main/src/Jeebs) | Logging and configuration types, lists and helper functions |
| [Jeebs.Config](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Config) | Checks `jeebsconfig.json` against its schema |
| [Jeebs.Cqrs](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Cqrs) | Commands and queries, sent through one dispatcher |
| [Jeebs.Cryptography](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Cryptography) | Password hashing and encryption |
| [Jeebs.Calendar](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Calendar) | iCalendar and JSON feeds of events |

### Apps

| Package | What it does |
| --- | --- |
| [Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps) | Console apps and background services |
| [Jeebs.Apps.Web](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps.Web) | MVC, Razor Pages and API apps |
| [Jeebs.Mvc](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc) | Controllers, alerts, menus and tag helpers |

### Data

| Package | What it does |
| --- | --- |
| [Jeebs.Data](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data) | Table mapping, query building and repositories |
| [Jeebs.Data.Common](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Common) | ADO.NET databases and units of work: **start here to use a database** |
| [Jeebs.Data.Adapters.Dapper](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Adapters.Dapper) | Runs queries with Dapper |
| [Jeebs.Data.Clients.MySql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.MySql) | MySQL and MariaDB |
| [Jeebs.Data.Clients.PostgreSql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.PostgreSql) | PostgreSQL |
| [Jeebs.Data.Clients.Rqlite](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.Rqlite) | rqlite |
| [Jeebs.Data.Clients.Sqlite](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.Sqlite) | SQLite |
| [Jeebs.Data.Clients.SqlServer](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Clients.SqlServer) | Microsoft SQL Server |
| [Jeebs.Data.Testing](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Data.Testing) | Helps unit test repository queries |

### Authentication

| Package | What it does |
| --- | --- |
| [Jeebs.Mvc.Auth](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc.Auth) | Signing in to MVC apps: **start here to add users** |
| [Jeebs.Auth.Jwt](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Jwt) | Creates and checks JSON Web Tokens |
| [Jeebs.Auth.Data](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data) | Stores users and roles |
| [Jeebs.Auth.Data.Clients.MySql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.MySql) | Users and roles in MySQL and MariaDB |
| [Jeebs.Auth.Data.Clients.PostgreSql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.PostgreSql) | Users and roles in PostgreSQL |
| [Jeebs.Auth.Data.Clients.Sqlite](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Data.Clients.Sqlite) | Users and roles in SQLite |

### Logging

| Package | What it does |
| --- | --- |
| [Jeebs.Logging.Serilog](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog) | Sends logs to the console, Seq or Slack |
| [Jeebs.Logging.Serilog.PostgreSql](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog.PostgreSql) | Adds logs from Npgsql |
| [Jeebs.Logging.Serilog.Sqlite](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Logging.Serilog.Sqlite) | Adds logs from System.Data.SQLite |

### Services

| Package | What it does |
| --- | --- |
| [Jeebs.Services](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services) | Service drivers and notifications |
| [Jeebs.Services.Drawing](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drawing) | Interfaces for resizing and cropping images |
| [Jeebs.Services.Drivers.Drawing.Skia](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Drawing.Skia) | Images with SkiaSharp |
| [Jeebs.Services.Drivers.Drawing.Stb](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Drawing.Stb) | Images in managed code only |
| [Jeebs.Services.Webhook](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Webhook) | The base for webhook drivers |
| [Jeebs.Services.Drivers.Webhook.Slack](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Webhook.Slack) | Sends messages to Slack |

### WordPress

| Package | What it does |
| --- | --- |
| [Jeebs.WordPress](https://github.com/bfren/jeebs/tree/main/src/Jeebs.WordPress) | Reads content from a WordPress database |

## Building from source

Clone with submodules (`git clone --recursive`, or `git submodule update --init` in an existing clone): the config schema comes from [bfren/schemas](https://github.com/bfren/schemas).

## History

I am definitely a backend developer at heart, although like everyone I have to write front-facing things sometimes!  However I am happiest when I'm writing code that makes frontend development easier - and more beautiful.

The code in these libraries has been under active development and use for over a decade, powering all my own websites, and some for other people as well.

### Jeebs v10 (under development)

Using [Ponytail](https://ponytail.dev) and Claude to improve the codebase, including moving to .NET 11.

### Jeebs v9

Jeebs v9 targets .NET 10 and switches from the `Maybe` project to use the more versatile `Wrap`, splitting `Maybe` and `Result` types, and bringing in `Id` and generic `Either` monads.

### Jeebs v8

Jeebs v8 targeted .NET 7 (<= 8.3.13), .NET 8 (>= 8.4.0), .NET 9 (>= 8.5.0) and finally .NET 10 (>= 8.6.0), applied StyleCop conventions and best practices, and removed two utility projects (`Maybe` and `Random`) to separate repos / packages (see [here](https://github.com/bfren/maybe) and [here](https://github.com/bfren/rnd)).

### Jeebs v7

Jeebs v7 took advantage of new features and optimisations in .NET 6, including support for the new minimal API, file-scoped namespaces, record structs, sealed `ToString()` methods, a new SkiaSharp driver (as System.Drawing was deprecated).

### Jeebs v6

Jeebs v6 brought a full rewrite of the WordPress library to take advantage of the new (improved for v6) Data libraries, a new Calendar library, some nifty new functions, many (many) more unit tests.

### Jeebs v5

Jeebs v5 came from a) rewriting the entire codebase to make use of improvements in .NET 5.0, and C# 8 &amp; 9, not least to null handling, and b) a COVID lockdown project of learning to write in F#.  I thought for a while I might completely switch, but I decided I would prefer to bring some of the things I loved about F# into my C#.

## License

> [MIT](https://mit.bfren.dev/2013)

## Copyright

> Copyright (c) 2013-2026 [bfren](https://bfren.dev)
> Unless otherwise stated
