# Jeebs v10

.NET 10 libraries (`src/`), their tests (`tests/`) and sample apps (`apps/`), all in `Jeebs (v10).slnx`.
Packages are versioned centrally in `Directory.Packages.props`; the release version is in `Version`.
The config schema comes from the `schemas` submodule (bfren/schemas), embedded by `Jeebs.Config`, so
clone with `--recursive` or run `git submodule update --init` first - the build fails without it.

## Before handing back C# changes

Run both and fix anything they report:

```bash
dotnet build "Jeebs (v10).slnx" --configuration Test -warnaserror
dotnet test --solution "Jeebs (v10).slnx" --configuration Test
```

The build is the only style gate. CI sets `CI=true`, which turns on `TreatWarningsAsErrors`, so
`-warnaserror` matches it locally. Only a few rules are warnings (`.editorconfig`: unnecessary
`using` IDE0005, formatting IDE0055, unused parameter IDE0060, naming IDE1006, file header IDE0073,
plus the `AnalysisLevel` recommended CA rules); every other style rule is a suggestion.

## Line endings

Every text file is LF with a final newline (`.gitattributes` `* text=auto eol=lf`, `.editorconfig`),
on every OS - write LF and don't convert. C# is indented with tabs. Check with
`git ls-files --eol | grep -E "w/(crlf|mixed)"`.

## Branches and commits

- Each piece of work has a GitHub issue; its branch is `<issue>-<short-slug>`, cut from `origin/main`.
- Commit messages say what changed, starting with an -ing verb, and end with ` - #<issue>`,
  e.g. `Fixing SQL Server paging without a sort - #606`.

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
