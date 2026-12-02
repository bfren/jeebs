# Jeebs v10

.NET 11 libraries (`src/`), their tests (`tests/`) and sample apps (`apps/`), all in `Jeebs (v10).slnx`.
Packages are versioned centrally in `Directory.Packages.props`; the release version is in `Version`.
The config schema comes from the `schemas` submodule (bfren/schemas), embedded by `Jeebs.Config`, so
clone with `--recursive` or run `git submodule update --init` first - the build fails without it.

## Shared rules

The shared bfren .NET rules (build and test, EditorConfig and LF line endings, style checking, issues, branches and stacked PRs, commit messages) come from the `dotnet` plugin in [bfren/dotnet](https://github.com/bfren/dotnet), turned on in `.claude/settings.json`. This file adds only what is specific to Jeebs:

- Build and test with `--configuration Test`, not `Debug`:

  ```bash
  dotnet build "Jeebs (v10).slnx" --configuration Test -warnaserror
  dotnet test --solution "Jeebs (v10).slnx" --configuration Test
  ```

## Tests

- One test project per `src` project, named `Tests.<Project>` (each `src` project exposes its
  internals to that name). Register it in the `.slnx` under `/tests/` with
  `<Build Solution="Release|*" Project="false" />`.
- Test files mirror the source: types under `_/<Type>/`, extension methods under
  `Extensions/<TypeExtensions>/`. One class per method, `<Method>_Tests`, in namespace
  `<SourceNamespace>.<Type>_Tests`.
- xUnit v3, NSubstitute, `Rnd` for random values, `Wrap.Testing` (`AssertOk`, `AssertFailure`).
  Use `// Arrange`, `// Act`, `// Assert`. Pass `TestContext.Current.CancellationToken` (or
  `Arg.Any<CancellationToken>()` in NSubstitute checks) where a method takes a token (xUnit1051).

## Code

- File headers: `// Jeebs Rapid Application Development` (`src`), `// Jeebs Unit Tests` (`tests`)
  or `// Jeebs Test Applications` (`apps`), then `// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013`.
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
- Data clients share one query builder in `src/Jeebs.Data/DbClient.CustomQueries.cs`; each client
  overrides only what differs (`RandomSort`, `GetLimitAndOffset`, `QueryTerminator`).
- `Data.Common` databases are async only, and go through `db.DoWorkAsync(unitOfWork => ...)` (the
  overloads without a unit of work use it too; Rqlite has its own client and is not affected). It commits when the work returns Ok and rolls back when it
  fails or throws; queries inside it take `unitOfWork`, not a transaction. The transaction is lazy:
  only a write begins it, and a read joins it only once begun, so read-only work has no transaction.
  Committing again after a successful commit returns Ok; committing after a rollback fails.
- Logging for a database driver lives in its own `src/Jeebs.Logging.Serilog.<Driver>` project as an
  `ILoggingConnector`, switched on by referencing that package (see `.PostgreSql`, `.Sqlite`).
  The exception is MySQL, whose logger has to be set on its `MySqlDataSource` in `MySqlDbClient`.
