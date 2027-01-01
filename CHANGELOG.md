# Changelog

All notable changes to Jeebs are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

For 10.0.0-beta.9 and earlier, see the [GitHub releases](https://github.com/bfren/jeebs/releases). For the breaking changes since v9, see [Upgrading from v9](#upgrading-from-v9).

## [Unreleased]

## [10.0.0-rc.1] - 2027-01-01

### Changed

- **Breaking:** updated to [Rqlite 2.0.0](https://github.com/bfren/rqlite/releases/tag/v2.0.0), from 2.0.0-beta.4, which stores a `byte[]` parameter as a BLOB, where it was base64 text: see [Upgrading from v9](#data) for what this needs. If your own code uses `IRqliteClient`, or your `Rqlite` settings have a `BaseAddress` with a path or a client with an empty name, see Rqlite's release notes for what else changed (#803, #819).
- Updated to [Wrap 3.0.0](https://github.com/bfren/wrap/releases/tag/v3.0.0) (with Wrap.Id.Dapper and Wrap.Testing), from 3.0.0-rc.7. More of Wrap's own failures set `Kind`, and `AssertOk(expected)` and `AssertSome(expected)` return the value (#803, #819).
- Updated to [MySqlConnector 3.1.1](https://github.com/mysql-net/MySqlConnector/releases/tag/3.1.1), from 3.1.0, which fixes a security hole: on Windows, a connection with `SslMode=VerifyFull` and `SslCa` could accept [a certificate for a different host](https://github.com/mysql-net/MySqlConnector/security/advisories/GHSA-cwmm-6395-fr7q). If yours now fails, check that the host name matches the server's certificate (#819).
- Updated to [Rnd 11.0.5](https://github.com/bfren/rnd/releases/tag/v11.0.5), from 11.0.3, with no change to its code (#819).
- A new logo, which is also the icon of the NuGet packages. Unlike the old one, it is clear at small sizes (#807).

### Fixed

- **Breaking:** on rqlite, queries that return a single value work, where `CountAsync()`, paged queries and a fluent query's `ExecuteAsync()` always failed. A model with its own `JsonConverter` is now given the value of a column instead of the whole row, so a converter that reads a row no longer works (#803).
- **Breaking:** on rqlite, a connection with an empty connection string uses your `Rqlite` settings (the client named in `DefaultClientName`, or the global options if there are no named clients), where it always used `http://localhost:4001`. If you have named clients but no `DefaultClientName`, it now throws (#803).

## [10.0.0-beta.13] - 2026-12-30

### Added

- `JwtConfig.GetTokenValidationParameters()` returns the settings used to check a token (#744).
- `IAuthDbClient.GetAuthConnectionString()` lets a client add settings to the connection string that only `AuthDb` uses. It has a default, so your own client only needs it if its database does (#795).
- Each package now has its own README, shown on NuGet, and the main README lists every package (#160).

### Changed

- **Breaking:** `DbConnectionConfig.AdditionalSettings` is removed, and so is the `additionalProperties` setting on a database connection in `jeebsconfig.json`, as nothing used either of them. Config files are now validated against the `2026-12` schema, so delete `additionalProperties` from your connections, or the app won't start, and change the `$schema` URL to `https://schemas.bfren.dev/jeebs/application/config/2026-12.json` (#746).
- **Breaking:** the SQLite client includes the schema in the table name, as the MySQL client does, so `new TableName("shop", "orders")` now means a table called `shop.orders`, not `orders`: rename the table in the database or remove the schema. Tables without a schema keep their names, but a name that contains a dot, such as `main.orders`, is now read as the whole table name (#743).
- **Breaking:** `AuthUserEntity.LastSignedIn` is no longer saved when you create or update a user, on any database, so changing a password can't overwrite a newer sign-in time. Use `UpdateLastSignInAsync` to set it (#743).
- `JsonF.CopyOptions()` copies every setting, not only the converters. If your app replaces `JsonF.Options`, its MVC JSON and `Op` results now use those settings too (#755).
- `Jeebs.Logging.Serilog.PostgreSql` no longer logs query parameter values, which could include password hashes (#745).
- **Breaking:** `JwtHandler`, `JwtRequirement` and `HttpF` are removed from `Jeebs.Mvc.Auth`, as ASP.NET Core now checks tokens itself. It also logs the ones it rejects, mostly at Information level under `Microsoft.AspNetCore.Authentication`, so you won't see them if `jeebs:logging:overrides` sets `Microsoft` to `Warning` (#744).
- **Breaking:** requests are checked with the settings in `jeebs:web:auth:jwt`, and no longer by `IAuthJwtProvider.ValidateToken`. If you registered your own `IAuthJwtProvider` to reject some tokens, such as revoked ones, move that check to `JwtBearerEvents.OnTokenValidated`, or those tokens will be accepted (#744).
- **Breaking:** an app using tokens won't start if `encryptingKey` is an empty string. Remove the setting if you don't encrypt tokens (#744).
- **Breaking:** a query fails if two filters use the same parameter name, where they shared one value and returned the wrong rows, so give each parameter in a custom `Where` its own name, even if the values match. Names that differ only by case or an `@`, `:` or `?` prefix count as the same, and `P0`, `P1` and so on are used by the other filters (#758).
- **Breaking:** a fluent query fails if the lambda in `Where`, `WhereIn`, `WhereNotIn` or `Sort` isn't a plain property, such as `x => x.Author.ToLower()`, where the filter or sort was ignored. `GetPropertyInfo` returns `None` for `x => !x.Active` and `x => x.Child.Name`, where it returned `Active` and `Name`, so they no longer use the wrong column (#758).
- **Breaking:** a null value in the parameters of a custom `Where` is sent to the database as `NULL`, where it was left out. The values in `IQueryParametersDictionary` are now `Maybe<object>`, where `None` means `NULL`: if you give the dictionary to a driver or an `IAdapter` yourself, call `DataF.GetDriverParameters` on it first (#758, #784).
- **Breaking:** updated to [Wrap 3.0.0-rc.7](https://github.com/bfren/wrap/releases/tag/v3.0.0-rc.7) (with Wrap.Id.Dapper and Wrap.Testing), from 3.0.0-rc.6. `M.None` and `R.Fail` now convert correctly to a `Maybe<object>` and a `Result<object>`, where they were wrapped as values (#784).
- **Breaking:** on a site that uses cookies, `WithJwt()` no longer makes a plain `[Authorize]` accept only tokens, which locked out users signed in with a cookie. If an action needs a token, use `[Authorize(Policy = "Token")]`, or it will accept cookies instead (#760).
- **Breaking:** `PostsAsync` and `PreviousAndNextPostsAsync` leave out WordPress posts protected with a password, where they were returned with their content: to get them, set `IncludeProtected`, and add a `Password` property to your model (not to your `WpPostEntity` type) to tell which they are. If you implement `IQueryPostsOptions` or `IQueryPostsPartsBuilder` yourself, add the new members (#759).
- **Breaking:** `PostsMetaAsync` leaves out the custom fields of WordPress posts protected with a password, and of their revisions, unless you set `IncludeProtected`. If you implement `IQueryPostsMetaOptions` or `IQueryPostsMetaPartsBuilder` yourself, add the new members (#782).
- **Breaking:** `PostsMetaAsync` returns only the custom fields of published WordPress posts, where it included drafts, private posts and posts in the bin: for another status, set `Status`, using `PostStatus.Inherit` for attachments, or `M.None` for any status. If you implement `IQueryPostsMetaOptions` or `IQueryPostsMetaPartsBuilder` yourself, add the new members (#783).
- **Breaking:** `MathsF` is removed, as nothing used it and it returned wrong numbers: `Factorial` was wrong above 20, and `Combinations` and `Permutations` used it. If your app uses it, write your own with `BigInteger` (#762).
- **Breaking:** an `ImmutableList` no longer equals a `PagedList`, a `ColumnList` or your own record that inherits from it, even with the same items, where the answer depended on which list came first. To compare only the items, use `SequenceEqual` (#788).
- **Breaking:** `CompareExtensions.ToOperator` has moved from each `Jeebs.Data.Clients.*` namespace to `Jeebs.Data`, so add `using Jeebs.Data;` where you call it. The SQLite client writes `=` where it wrote `==`, which means the same (#763).
- `GetOperator`, `GetParamRef` and `JoinList` have a default in `DbClient`, so a custom client only needs to override them if its database differs (#763).
- **Breaking:** `Jeebs.Data.Common.Adapter`, `EntityNotMappedException` and `UnableToConnectToDatabaseException` are removed, as nothing used them. If your adapter inherits from `Adapter`, implement `IAdapter` instead (#763).
- **Breaking:** dates you send to MySQL through `IAuthDb` can't be local, such as `DateTime.Now`, or the query fails. Use `DateTime.UtcNow` (#795).

### Fixed

- `MigrateToLatest` can set up a new MySQL database with the server's default settings, where it failed on MySQL 8 and later because of a function that nothing uses. Databases that already have the tables are not affected (#794).
- The last sign-in time is right on MySQL when the app and the server use different time zones, as it is now saved and read as UTC. Stop the old version of your app, then run `MigrateToLatest` before anyone signs in, to convert the times already saved, and see [Upgrading from v9](#auth-and-security) for what else to check (#795).
- WordPress queries can read a date of `0000-00-00 00:00:00`, which WordPress can leave on a draft, where the whole query failed: it is read as `DateTime.MinValue`, so don't save it back, or WordPress will see a date in the year 1. `AllowZeroDateTime` in the connection string is ignored for WordPress, so change any `MySqlDateTime` properties in your models to `DateTime` (#796).
- WordPress queries that filter by status or type work when another database, such as `AuthDb`, is created before the WordPress one, where they failed (#783).
- `[Authorize(Roles = "Admin")]` works with the `jwt` scheme, where it always answered 401. A valid token for a user without the role now gets 403 (#744).
- `Jeebs.Auth.Data.Clients.Sqlite` works: it can create users, sign them in and save when they last signed in. Run `MigrateToLatest` to update your tables, which clears any last sign-in times saved by v8 (#743).
- `AuthRoleEntity` can be read, updated and deleted on MySQL, PostgreSQL and SQLite, whose role table had no `role_version` column. Run `MigrateToLatest` to add it, but if you added the column yourself, drop it first, or the migration fails (#749).
- Deleting a role or user with `AuthRoleRepository` or `AuthUserRepository` also deletes the `user_role` rows that link to it, so a new role or user given the same ID can't pick them up. Rows left behind by earlier deletes are not removed (#752).
- `VCalendar` writes the end date of an all-day event, so one lasting several days shows in full, and no longer writes a time zone for it, which iCalendar does not allow. `EventModel.End` is the last day of the event, so if your app sets it to the day after, change it (#745).
- Saving an image as `ImageFormat.Unsupported` with the Stb driver throws `ArgumentOutOfRangeException`, instead of writing an empty file (#745).
- The message shown when an MVC app has no error view includes the name of the missing view (#745).
- The query cache no longer returns rows fetched with different values in Dapper parameters or dates. Queries using Dapper's `DynamicParameters`, or a `Jsonb`, `DbString` or table-valued parameter, are no longer cached, and dates that differ by less than a second are cached separately (#755).
- Dates read from the query cache are the same as those read from the database, where they lost fractions of a second and could shift by the server's UTC offset (#755).
- Properties marked `[JsonIgnore]` keep their values when a model is read from the query cache, where they were reset to their defaults with no error, and parameters that differ only in one are cached separately. Their values are now stored in the cache, so if one is secret, make sure only your app can read the cache (#791).
- WordPress posts with a `TermList` are cached, where the query ran again every time. The model needs a parameterless constructor and an empty list as its default value, as in the README (#755).
- A failed `Where` or `Sort` no longer breaks the fluent query it was called on, only the query it returns. If your app ignores the returned query and runs the original, it won't see the error any more, so use the returned one (#766).
- A user who is given or loses super permission is signed out of their cookie at their next request, where they kept the old permission while the cookie lasted. If your app adds the `IsSuper` claim itself for a user who isn't super in the database, they will be signed out every time, so use your own claim instead (#760).
- An `Op` holding a failure with an exception sends "Sorry, something went wrong." to the browser and logs the full failure, where it sent the failure's text, such as the SQL of a failed query. To show something else, set your own message (#761).
- The subject of an `<email>` link is encoded, where one such as "Q&A" was cut short at the `&`. If your app encodes the subject itself, stop, or it will be encoded twice (#761).
- Dates with no time zone, such as those from MySQL, are written to JSON as they are, where they shifted by the server's UTC offset, and a date read from JSON with an offset, such as `+02:00`, is converted to the right UTC time. If your app stores local times with no time zone, set their `Kind` to `Local` to have them converted to UTC (#757).
- `JsonCalendar` writes event times as they are, where it converted them to UTC (#757).
- `VCalendar` marks `CREATED`, `LAST-MODIFIED` and `DTSTAMP` as UTC, as iCalendar requires. A `LastModified` with no time zone is treated as UTC (#757).
- `DateTime.ToSortableString()` writes a date with no time zone as it is, where it shifted by the server's UTC offset. If your app passes local times with no time zone, set their `Kind` to `Local` to have them converted to UTC (#773).
- The address of a webhook, which is a secret, is no longer logged by .NET's `HttpClient` when a message is sent, as messages now use their own HTTP client. If your app sets up the default one, such as with a proxy, do the same for `ServicesConfig.WebhookHttpClient`, and if it doesn't use `Jeebs.Apps`, register the client yourself, as in the [README](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Webhook) (#756).
- Two `ImmutableList`s with the same items have the same hash code, so a `HashSet` keeps only one and a dictionary lookup finds it (#762).

## [10.0.0-beta.12] - 2026-12-29

### Changed

- **Breaking:** updated to [Wrap 3.0.0-rc.6](https://github.com/bfren/wrap/releases/tag/v3.0.0-rc.6) (with Wrap.Id.Dapper and Wrap.Testing), from 3.0.0-rc.4. If your own code uses Wrap directly, see also the [3.0.0-rc.5 release](https://github.com/bfren/wrap/releases/tag/v3.0.0-rc.5), which changes what `Wrap()` does with a list (#737).
- **Breaking:** a Dapper query fails if an ID column holds a value that isn't an ID, such as the text `abc`, which used to be read as the default ID with no error. Check any ID column stored as text or bytes before you upgrade (#737).
- **Breaking:** `FormatWith` keeps a number in braces as text if the message also has a named placeholder, where an array's values used to fill it. Give every placeholder a name in a message that mixes them, such as `"{Name} has {0}"` (#737).
- Updated to [MySqlConnector 3.1.0](https://github.com/mysql-net/MySqlConnector/releases/tag/3.1.0), from 3.0.0, and to [System.IdentityModel.Tokens.Jwt 8.26.0](https://www.nuget.org/packages/System.IdentityModel.Tokens.Jwt/8.26.0) and the matching Microsoft.IdentityModel packages, from 8.25.0 (#737).

### Fixed

- `FormatWith` pads a named placeholder that has an alignment, such as `{Total,8}`, instead of leaving it in the text and giving its value to the next one. A stray brace beside a placeholder, as in `{A {Id}}`, no longer stops the message being filled in (#737).

## [10.0.0-beta.11] - 2026-12-23

### Changed

- **Breaking:** custom `DbClient` subclasses must implement `InsertedIdQuery`, the query that returns the ID of the row just inserted. The create, retrieve, update and delete queries now have shared defaults, so a subclass only needs to override the ones that differ (#721).
- **Breaking:** `VersionF.GetJeebsVersionAsync()` is replaced by the property `VersionF.JeebsVersion`, which reads the version from the assembly. The method returned it with a newline on the end (#717).
- **Breaking:** updated to [Wrap 3.0.0-rc.4](https://github.com/bfren/wrap/releases/tag/v3.0.0-rc.4) (with Wrap.Id.Dapper and Wrap.Testing), from 3.0.0-rc.2. If your own code uses Wrap directly, see also the [3.0.0-rc.3 release](https://github.com/bfren/wrap/releases/tag/v3.0.0-rc.3), which removes the `Wrap.Mvc` package (#730).
- Updated to [Rnd 11.0.3](https://github.com/bfren/rnd/releases/tag/v11.0.3), from 11.0.2 (#730).

## [10.0.0-beta.10] - 2026-12-16

### Changed

- **Breaking:** updated to [Wrap 3.0.0-rc.2](https://github.com/bfren/wrap/releases/tag/v3.0.0-rc.2) (with Wrap.Id.Dapper, Wrap.Mvc and Wrap.Testing), from 3.0.0-beta.2. If your own code uses Wrap directly, it needs the same changes as Jeebs did: `F.DefaultCulture` is now `F.DisplayCulture`, the parse functions for each type are now `M.Parse<T>` (so `M.ParseInt32(s)` is `M.Parse<int>(s)`), and `Iterate` is replaced by `foreach` (#713).
- **Breaking:** `JsonF` reads a `DateTime` with the invariant culture, not Wrap's default culture, so a date written with slashes is read month first: `"01/02/2026"` is now 2 January, not 1 February, and `"13/02/2026"` can't be read, so it gives `DateTime.MinValue`. ISO 8601 dates, such as `"2026-02-01T10:00:00Z"`, are read as before (#713).

### Fixed

- Disabling or deleting a user now ends their cookie sessions. `WithCookie()` reads the user on each signed-in request, and signs them out if they are disabled or can't be read, which includes a failed database query. Before, the cookie was trusted until it expired. Nothing is checked if the cookie has no user ID, or no `IAuthDataProvider` is registered (#688).
- `ChangeUserPasswordAsync` fails for a disabled user, as `ValidateUserAsync` does. Before, a disabled user who was still signed in could change their password (#688).

## Upgrading from v9

The breaking changes between v9 and v10 so far, whichever prerelease they arrived in.

### Platform and dependencies

- Jeebs targets .NET 11, so install the .NET 11 SDK and retarget your apps to `net11.0` (#653).
- Wrap is updated from 1.4.2 to 3.0.0, and `FailureValue` is now `Failure` wherever a public API took or returned it. If your own code uses Wrap directly, see the [Wrap releases](https://github.com/bfren/wrap/releases) for what to change (#664, #711, #713, #730, #737, #784, #819).
- Constructors on the abstract types `AuthRoleModel`, `AuthUserModel<TRole>` and `RqliteDb` are now `protected`. Derived classes are unaffected (#667).

### Data

- Units of work are async only: `StartWork()`, `Commit()`, `Rollback()` and `IDisposable` are gone, and `StartWorkAsync()` is no longer on `IDb`. Use `db.DoWorkAsync(unitOfWork => ...)`, which commits if the work returns Ok and rolls back if it fails or throws, where v9 committed even after a failure (#604, #634).
- `CommitAsync` returns `Result<bool>`: Ok again on a repeat commit, and a failure after a rollback (#604, #634).
- Queries in a unit of work take the `IUnitOfWork` instead of an `IDbTransaction`, e.g. `repo.CreateAsync(entity, unitOfWork)`, and `IAdapter` methods take the connection as well as the transaction. Only a write begins the transaction, so reads before one run without it (#634).
- Custom `DbClient` subclasses must implement `RandomSort`, `GetLimitAndOffset(ulong? maximum, ulong skip, bool sorted)` and `InsertedIdQuery` (#606, #721).
- `SortOrderExtensions.ToOperator` has moved to the `Jeebs.Data` namespace (#606).
- `CompareExtensions.ToOperator` has moved to the `Jeebs.Data` namespace (#763).
- `Jeebs.Data.Common.Adapter`, `EntityNotMappedException` and `UnableToConnectToDatabaseException` are removed, as nothing used them. If your adapter inherits from `Adapter`, implement `IAdapter` instead (#763).
- The SQLite client includes the schema in the table name, as the MySQL client does, so `new TableName("shop", "orders")` means a table called `shop.orders`, not `orders`. If your tables have a schema, rename them in the database or remove the schema (#743).
- A query fails if two filters use the same parameter name, where they shared one value. Names that differ only by case or an `@`, `:` or `?` prefix count as the same, and `P0`, `P1` and so on are used by the other filters. Give each parameter in a custom `Where` its own name (#758).
- A fluent query fails if the lambda in `Where`, `WhereIn`, `WhereNotIn` or `Sort` isn't a plain property, such as `x => x.Author.ToLower()`, where the filter or sort was ignored. `GetPropertyInfo` returns `None` for `x => !x.Active` and `x => x.Child.Name` (#758).
- A null value in the parameters of a custom `Where` is sent as `NULL`, where it was left out. The values in `IQueryParametersDictionary` are `Maybe<object>`, so if you give the dictionary to a driver or an `IAdapter` yourself, call `DataF.GetDriverParameters` on it first (#758, #784).
- Fluent queries with an empty `WhereId` or `WhereIn` list match no rows, instead of ignoring the list. `CountAsync` fails, as `QueryAsync` does, on query errors or with no WHERE (#634).
- CRUD queries bind the ID as `@Id` instead of writing it into the SQL, so Dapper apps that update or delete need the ID type handlers (`AddIdTypeHandlers`), as reading already did. `IDbClient.GetRetrieveQuery`, `GetUpdateQuery` and `GetDeleteQuery` no longer take an `id` (#634).
- A Dapper query fails if an ID column holds a value that isn't an ID, such as the text `abc`, which used to be read as the default ID. Check any ID column stored as text or bytes before upgrading (#737).
- `IDbClient.GetQuery<TEntity, TModel>((string, Compare, dynamic)[])`, `DataF.ConvertPredicatesToColumns` and `Jeebs.Data.Db.LogQuery` are removed. `Data.Common` databases keep their own `LogQuery` (#634, #656).
- SQLite and Rqlite count queries use `COUNT(*)`, and SQL Server paging without a sort adds `ORDER BY (SELECT NULL)` (#606).
- `RqliteDb.StartWork()` is renamed `Connect()`, as it only creates a client (#636). Its `ExecuteAsync` returns `false` when no rows change, which includes DDL such as `CREATE TABLE` (#610).
- On rqlite, a `byte[]` parameter is stored as a BLOB, where it was base64 text. This needs rqlite 8.31.0 or later and a column declared `BLOB`, and a filter on the bytes won't match a value already stored until you save it again. If your own code uses `IRqliteClient`, see the [Rqlite 2.0.0 release](https://github.com/bfren/rqlite/releases/tag/v2.0.0) for what else changed (#819).
- On rqlite, a model with its own `JsonConverter` is given the value of a column instead of the whole row, so a converter that reads a row no longer works (#803).
- On rqlite, a connection with an empty connection string uses your `Rqlite` settings, where it always used `http://localhost:4001`. If you have named clients, set `DefaultClientName`, or it throws (#803).
- `MySqlDbClient` constructors (data and auth) take an `ILoggerFactory`, which DI supplies in Jeebs apps. The `Jeebs.Logging.Serilog.MySql` package is gone: MySqlConnector logs through the app's `ILoggerFactory`, at warnings only unless `jeebs:logging:overrides` sets `"MySqlConnector"` to another level (#613).
- `DapperAdapter` has four constructors: `()`, `(ICacheService)`, `(ITypeMapper)` and `(ITypeMapper, ICacheService?)`. DI uses the Dapper type mapper and no cache for whichever is not registered (#654, #667).

### Query cache

- `QueryCacheSeconds` set to a whole number of minutes now caches, where it was silently off. Cache keys include a hash of the connection string and the result type, so existing distributed cache entries are not reused (#654, #662).
- `AddDataQueryCache()` now caches PostgreSQL queries, and no longer caches anything from the Auth database client, even when it is also the main `IDbClient` (#655).

### Auth and security

- Auth emails are stored and looked up trimmed and lower case. On PostgreSQL and SQLite, lowercase existing emails before upgrading, or those users can't sign in: the [beta.7 release notes](https://github.com/bfren/jeebs/releases/tag/v10.0.0-beta.7) have the SQL and what to check (#655).
- On a site that uses cookies, `WithJwt()` no longer makes a plain `[Authorize]` accept only tokens. **If an action needs a token, use `[Authorize(Policy = "Token")]`, or it will accept cookies instead** (#760).
- Tokens are checked with the settings in `jeebs:web:auth:jwt`, and no longer by `IAuthJwtProvider.ValidateToken`. If you registered your own `IAuthJwtProvider` to reject some tokens, such as revoked ones, move that check to `JwtBearerEvents.OnTokenValidated`, or those tokens will be accepted (#744).
- `JwtHandler`, `JwtRequirement` and `HttpF` are removed from `Jeebs.Mvc.Auth`, as ASP.NET Core checks tokens itself (#744).
- An app using tokens won't start if `encryptingKey` is an empty string. Remove the setting if you don't encrypt tokens (#744).
- `AuthUserEntity.LastSignedIn` is not saved when you create or update a user. Use `UpdateLastSignInAsync` to set it (#743).
- MySQL saves the last sign-in time as UTC, where it used the server's time zone. Stop the old version of your app, then run `MigrateToLatest` before anyone signs in, to convert the times already saved. Times saved by the new version before that, or by the old version after it, are wrong until each user next signs in, and so are all of them if the server's time zone has changed. If your app reads `user_last_signed_in` without `IAuthDb`, treat it as UTC (#795).
- Dates you send to MySQL through `IAuthDb` can't be local, such as `DateTime.Now`, or the query fails. Use `DateTime.UtcNow` (#795).
- String-key `Locked` boxes made with v9 can't be opened, because the key is derived with Argon2. Byte-key boxes are unaffected (#608).
- New password hashes use Argon2 Interactive. Old ones still verify, and are rehashed at the next sign-in (#608).
- `AuthController.SignOut` is POST-only with an anti-forgery token, so sign-out links must become forms. A failed sign-in shows the form again with an error alert, keeping the email (#637).
- Failed sign-ins log the reason at Warning and the attempt at Information, where both were Error (#655).

### Web

- `MvcApp`, `ApiApp` and `RazorApp` now get request logging, site verification, the exception handler, status-code pages and HSTS, which they silently lacked. Production errors in MVC and Razor apps go to `/Error` (the `ErrorController`), and error views are sent with their real status code instead of 200 (#624).
- `MvcController.Process` is removed, as it blocked a thread on failure. Use `ProcessAsync`, which has a new `(Result<T>, Func<T, IActionResult>)` overload (#632).
- `Menu.LoadUri` returns `ValueTask<string>` and has no `StringBuilder` parameter (#610).

### Config and logging

- `azure:dataProtection` is removed from the config schema, as nothing used it, and `azure` allows no unknown keys, so delete that section from `jeebsconfig.json`. `DataProtectionConfig` and `AzureConfig.Verification` are gone (#656).
- `DbConnectionConfig.AdditionalSettings` is removed, and so is the `additionalProperties` setting on a database connection, as nothing used them. Delete `additionalProperties` from the connections in `jeebsconfig.json`, or the app won't start (#746).
- `AzureConfig.Redirections` is renamed `KeyVault`, and binds from `azure:keyVault` (#673).
- `jeebsconfig.json` is validated with NJsonSchema (MIT) instead of Newtonsoft.Json.Schema (AGPL). It accepts the same files, but the text of `ConfigSchemaValidationFailedException` is worded differently (#641).
- `SerilogLogger.ConsoleMessagePrefix` is gone. With `addPrefix`, the app name appears in console output only, not in the message stored by Seq, files or database sinks (#628).
- Query parameter values are no longer logged, either in adapter errors or in the Verbose query log (#655, #656).

### Images and webhooks

- `ImageFormat.Bmp`, `Gif` and `Ico` are removed, as Skia can't write them. The rest are renumbered `Unsupported = 0` (new), `Jpeg = 1` and `Png = 2` (were 3 and 4), so convert any format stored or sent as a number (#648, #653).
- `IImageDriver.FromStream` returns `Result<IImageWrapper>`. It and `FromFile` fail with "Not a valid image." instead of throwing (#648).
- `IImageWrapper` is `IDisposable`, so dispose each wrapper, including the one `ApplyMask` returns (#648).
- The Skia driver now brings the Linux native library. Publish with a runtime identifier (e.g. `-r linux-x64`), as a publish without one copies SkiaSharp's native libraries for every platform, about 470 MB (#648).
- `IWebhookMessage.Fields` and `UnknownMessageLevelException` are removed, as nothing used them (#656).

### WordPress

- `AddWordPressInstance(...).Using<TWp, TWpConfig>()` no longer registers `IDbClient`, `IAdapter`, `ITypeMapper` or `ICacheService` for the whole app: each instance gets its own cached MySQL client. Apps that relied on those must register them with `AddData<TDb, TDbClient, TAdapter>()` (#654).
- `WpDb` registers `BooleanTypeHandler`, so `IsApproved` and `Visible` read correctly: text is true only for `1`, `y`, `yes` or `true`. Dapper's handlers are global, so it applies to every database in the app, where real booleans and numbers read as before (#677).
- `PostsAsync` and `PreviousAndNextPostsAsync` leave out posts protected with a password, where they were returned with their content. To get them, set `IncludeProtected`, and add a `Password` property to your model (not to your `WpPostEntity` type) to tell which they are (#759).
- `PostsMetaAsync` leaves out the custom fields of posts protected with a password, and of their revisions, unless you set `IncludeProtected` (#782).
- `PostsMetaAsync` returns only the custom fields of published posts, where it returned those of any status. For another status, set `Status`: use `PostStatus.Inherit` for attachments, or `M.None` for any status (#783).
- If you implement `IQueryPostsOptions`, `IQueryPostsPartsBuilder`, `IQueryPostsMetaOptions` or `IQueryPostsMetaPartsBuilder` yourself, add the new members (#759, #782, #783).
- `AuthorIsSubscribed` (a plugin's column) and `IsAutoloaded` are removed from the comment and option entities and tables (#677).

### Functions and collections

- `VersionF.GetJeebsVersionAsync()` is replaced by the property `VersionF.JeebsVersion`, which reads the version from the assembly (#717).
- `MathsF` is removed, as nothing used it and it returned wrong numbers for larger values. If your app uses it, write your own with `BigInteger` (#762).
- An `ImmutableList` never equals a `PagedList`, a `ColumnList` or your own record that inherits from it, even with the same items. To compare only the items, use `SequenceEqual` (#788).
- `ThreadF.FireAndForget(Action)` is removed. Use `FireAndForget(Func<Task>)`, or the overload with `onError` (#610).
- `string.ToASCII()` is renamed `ToHtmlEntities()`, and encodes every character instead of turning non-ASCII into `?` (#626).
- `ReplaceNonLetter()` with no argument also removes digits and underscores, which changes `ToPascalCase` and `ToCamelCase` for input that has them (#673).
- `JsonF` reads a `DateTime` with the invariant culture, so a date written with slashes is read month first. ISO 8601 dates are read as before (#713).
- `FormatWith` keeps a number in braces as text if the message also has a named placeholder, so give every placeholder a name in a message that mixes them, such as `"{Name} has {0}"` (#737).

[Unreleased]: https://github.com/bfren/jeebs/compare/v10.0.0-rc.1...HEAD
[10.0.0-rc.1]: https://github.com/bfren/jeebs/compare/v10.0.0-beta.13...v10.0.0-rc.1
[10.0.0-beta.13]: https://github.com/bfren/jeebs/compare/v10.0.0-beta.12...v10.0.0-beta.13
[10.0.0-beta.12]: https://github.com/bfren/jeebs/compare/v10.0.0-beta.11...v10.0.0-beta.12
[10.0.0-beta.11]: https://github.com/bfren/jeebs/compare/v10.0.0-beta.10...v10.0.0-beta.11
[10.0.0-beta.10]: https://github.com/bfren/jeebs/compare/v10.0.0-beta.9...v10.0.0-beta.10
