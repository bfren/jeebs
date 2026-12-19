# Jeebs v10

.NET 11 libraries (`src/`), their tests (`tests/`) and test apps (`apps/`), all in `Jeebs (v10).slnx`.
The apps are only for testing things out, not samples to copy, and are never deployed: don't report their security as
a finding (#722).
Packages are versioned centrally in `Directory.Packages.props`; the release version is in `Version`.
The config schema comes from the `schemas` submodule (bfren/schemas), embedded by `Jeebs.Config`, so
clone with `--recursive` or run `git submodule update --init` first - the build fails without it.

## Shared rules

The shared bfren .NET rules come from the `dotnet` plugin in [bfren/dotnet](https://github.com/bfren/dotnet), turned on in `.claude/settings.json`. This file adds only what is specific to Jeebs.

## Tests

- Register each test project in the `.slnx` under `/tests/` with `<Build Solution="Release|*" Project="false" />`.
- Test files mirror the source: types under `_/<Type>/`, extension methods under
  `Extensions/<TypeExtensions>/`. One class per method, `<Method>_Tests`, in namespace
  `<SourceNamespace>.<Type>_Tests`.

## Code

- Code returns `Result<T>` / `Maybe<T>` from the Wrap package. A failure with a fixed message is a
  generated `[Failure]` method, declared at the end of its type (the type is `partial`):
  `[Failure("Message {Value}.")] private static partial Failure MessageFailed(string value);`, returned as
  `return MessageFailed(value);`. The generator sets the context, so don't add `WithContext(nameof, nameof)`,
  unless the context is only known at run time (e.g. `GetType().Name` or a caller's name passed in).
  With an exception, add an `Exception e` parameter to the generated method and pass the exception:
  `[Failure("Message.")] private static partial Failure MessageFailed(Exception e);`, returned as
  `return MessageFailed(e);`. The level is Error whenever an exception is passed, so the attribute needs no level.
  `R.Fail` is only for an exception with no fixed
  message (`R.Fail(e)`) and messages built at run time.
- Data clients share one query builder in `src/Jeebs.Data/DbClient.CustomQueries.cs`, and one set of create,
  retrieve, update and delete queries in `DbClient.StandardQueries.cs`. Each client overrides only what differs
  (`RandomSort`, `GetLimitAndOffset`, `QueryTerminator`, `InsertedIdQuery`).
- `Data.Common` databases are async only, and go through `db.DoWorkAsync(unitOfWork => ...)`. Queries inside
  it take `unitOfWork`, not a transaction. Rqlite has its own client and is not affected. The XML docs on
  `IDb.DoWorkAsync` and `IUnitOfWork` say when the transaction begins, commits and rolls back.
- Logging for a database driver lives in its own `src/Jeebs.Logging.Serilog.<Driver>` project as an
  `ILoggingConnector`, switched on by referencing that package (see `.PostgreSql`, `.Sqlite`).
  The exception is MySQL, whose logger has to be set on its `MySqlDataSource` in `MySqlDbClient`.
