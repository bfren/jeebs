# Audit fix plan

Seven audits so far, phases 1–22 done, phases 23–24 planned. Each phase is one issue / branch, one commit per item, and ends with:

```bash
dotnet test --solution "Jeebs (v10).slnx" --configuration Test
dotnet format style "Jeebs (v10).slnx" --verify-no-changes --include <changed .cs files>
```

Mark items `[x]` as they land.

## Status

| Phases | Audit | Items | Issues / PRs | Done |
|---|---|---|---|---|
| 1–7 | First audit, 2026-11-07 (v9.4.4) | #1–#16 | #602–#612 | yes |
| 8–11 | Second audit, 2026-11-07 (v10.0.0-beta.1) | B1–B12 | #624–#632 | yes |
| 12–15 | Third audit, 2026-11-08 (v10.0.0-beta.1) | C1–C14 | #634, #637, #639, #641 | yes |
| 16–17 | Fourth audit, 2026-11-11 (v10.0.0-beta.2) | D1–D14 | #647, #648 | yes (D10 won't do) |
| 18–20 | Fifth audit, 2026-11-21 (v10.0.0-beta.2) | E1–E13 | #654, #655, #656 | yes |
| 21–22 | Sixth audit, 2026-11-29 (v10.0.0-beta.8) | F1–F9 | #677 | yes |
| 23–24 | Seventh audit, 2026-12-01 (v10.0.0-beta.8) | G1–G6 | #679, #688 | no |

Released in **v10.0.0-beta.2** (2026-11-10, #645 / #646), the first published v10 pre-release
(beta.1 was never released), then beta.7 (2026-11-27) and beta.8 (2026-11-29). Beta.2's release
notes were built from the breaking changes list below, so the 10.0.0 notes should start from
beta.2's and add only what lands after it.

### Done after all

- **#12 reads without a transaction** (first audit, put off as "won't do"). Done in phase 12
  (#635): the unit of work's transaction is lazy, so only a write begins it and read-only work has
  none, and `IAdapter` methods take the `IDbConnection` with a nullable `IDbTransaction`.

### Won't do

- **Rate limiting on the sign-in route.**
- **D7 greedy shortcode regexes in `GenerateExcerpt`.** WordPress shortcodes don't nest or sit
  side by side in our content, so losing the text between two of them is acceptable.
- **ImageSharp as an image driver.** Six Labors Split License: Apache 2.0 only for open-source use,
  a transitive dependency, under 1M USD revenue or non-profits, otherwise paid - and 4.x fails Release
  builds of the project that references it without a licence key. The Stb driver (D15) is used instead.
- **D10 custom fields query per post** (`QueryPostsF.HydrateAsync.cs`, `AttachmentCustomField.cs`,
  `TermCustomField.cs`). Each attachment field runs a posts query plus a meta query for every post
  (about 120 queries for 20 sermons with three attachment fields), and batching them means changing
  `ICustomField.HydrateAsync` from one post to many. Not worth the refactor (2026-11-29): the live
  sermons pages load quickly, and with live `db:queryCacheSeconds` at 10 the WordPress queries go
  through its own shared `DistributedMemoryCache`, so a page runs them at most once per 10 seconds
  however many people view it - more load means more cache hits, not more queries. Revisit if the
  cache is turned off or a page is slow.

### Not audited yet

Nothing left: the sixth audit covered WordPress tables, entities and enums, `Data.Testing` and the
remaining sample apps. (The `Rqlite` package creates its clients through `IHttpClientFactory`,
so `Connect()` reuses pooled HTTP connections - checked in the fifth audit.) The sixth audit ran the
tests (2,269 passed) and checked F1 against Dapper in a scratch program, but no audit has started
an app or queried a real database, so the other findings come from reading the code.

### Since the fifth audit

- **#673 doc comments** (the "next audit" item): every XML doc comment in `src` checked and fixed,
  plus four bugs found while reading them - PostgreSQL migration 6 now drops the update last sign
  in function, `TrimStart(string)` no longer returns an empty string, `ReplaceNonLetter()` replaces
  every non-letter (not only non-word characters), and `AzureConfig.Redirections` is renamed `KeyVault`
  so it binds from `azure:keyVault`.
- **#675 PostgreSQL user roles**: auth migration 4 made `user_role_user_id` / `user_role_role_id`
  `GENERATED ALWAYS AS IDENTITY`, so adding a role to a user failed. Migration 8 drops the identity.

---

## Breaking changes for the major version release notes

- **Unit of work:** async only - `StartWork()`, `Commit()`, `Rollback()` and `IDisposable` are gone,
  and `StartWorkAsync()` is no longer on `IDb`. Use `db.DoWorkAsync(unitOfWork => ...)`: it commits
  if the work returns Ok (like v9's commit-on-dispose, except that a Failure now rolls back instead
  of committing), and rolls back if it throws. `CommitAsync` now
  returns `Result<bool>` (Ok again on a repeat commit, a failure after a rollback).
- **Queries in a unit of work** take the `IUnitOfWork` instead of an `IDbTransaction`
  (`db.ExecuteAsync(sql, param, type, unitOfWork)`, `repo.CreateAsync(entity, unitOfWork)`). Its transaction is only
  begun by the first write, so reads before any write run without one. `IAdapter` methods now take
  the connection as well as the transaction.
- **Query builder:** custom `DbClient` subclasses must implement `RandomSort` and
  `GetLimitAndOffset(ulong? maximum, ulong skip, bool sorted)`.
- **`SortOrderExtensions.ToOperator`** moved to the `Jeebs.Data` namespace.
- **`ThreadF.FireAndForget(Action)`** removed; use `FireAndForget(Func<Task>)` or the
  `onError` overload.
- **`Menu.LoadUri`** delegate now returns `ValueTask<string>` and has no `StringBuilder` parameter.
- **Encryption:** string-key `Locked` boxes made before phase 6 can't be opened (new Argon2
  key derivation). Byte-key boxes are unaffected.
- **Passwords:** new hashes use Argon2 Interactive; old hashes still verify and are re-hashed
  on the next sign-in.
- **Rqlite:** `RqliteDb.StartWork()` is renamed `Connect()` - it only creates a client and never began a unit of work.
- **Rqlite:** `ExecuteAsync` returns `false` when no rows change (including DDL).
- **SQLite / Rqlite:** count queries use `COUNT(*)`; SQL Server paging without a sort adds
  `ORDER BY (SELECT NULL)`.
- **MySQL:** `MySqlDbClient` (data and auth) constructors take an `ILoggerFactory`, which DI
  supplies in Jeebs apps. The `Jeebs.Logging.Serilog.MySql` package is gone: MySqlConnector
  logs through the app's `ILoggerFactory` (Serilog in Jeebs apps) instead, with no package to
  add. It shows warnings only unless `jeebs:logging:overrides` sets `"MySqlConnector"` to
  another level (e.g. `"Debug"`).
- **Web apps:** `MvcApp` / `ApiApp` / `RazorApp` now get request logging, site verification,
  the exception handler, status-code pages and HSTS, which they silently lacked. Production
  errors in MVC and Razor apps now go to `/Error` (the `ErrorController`), and error views are
  sent with their real status code instead of 200.
- **Controllers:** `MvcController.Process` is removed (it blocked a thread on failure); use
  `ProcessAsync`, which now has a `(Result<T>, Func<T, IActionResult>)` overload.
- **Logging:** `SerilogLogger.ConsoleMessagePrefix` is gone. With `addPrefix` the app name now
  appears in console output only, not in the message stored by Seq, files or database sinks.
- **`string.ToASCII()`** is renamed `ToHtmlEntities()`, and encodes every character (accents,
  emoji) instead of turning non-ASCII into `?`.
- **Fluent queries:** an empty `WhereId` / `WhereIn` list now matches no rows instead of being
  ignored, and `CountAsync` fails (like `QueryAsync`) on query errors or when there is no WHERE.
- **CRUD queries** bind the ID as `@Id` instead of writing it into the SQL, so Dapper apps that
  update or delete need the ID type handlers (`AddIdTypeHandlers`), as reading already did.
  `IDbClient.GetRetrieveQuery` / `GetUpdateQuery` / `GetDeleteQuery` no longer take an `id`.
- **`IDbClient.GetQuery<TEntity, TModel>((string, Compare, dynamic)[])`** and
  `DataF.ConvertPredicatesToColumns` are removed.
- **Auth:** `AuthController.SignOut` is POST-only with an anti-forgery token; sign-out links
  must become forms. A failed sign in now shows the form again with an error alert, keeping the email.
- **Config schema:** `jeebsconfig.json` is validated with NJsonSchema (MIT) instead of
  Newtonsoft.Json.Schema (AGPL). It accepts the same files, but the error text in
  `ConfigSchemaValidationFailedException` is worded differently.
- **Images:** `ImageFormat.Bmp`, `Gif` and `Ico` are removed (Skia can't write them; saving crashed).
  The remaining values are renumbered: `Unsupported = 0` (new), `Jpeg = 1`, `Png = 2` (were 3 and 4),
  so any format stored or sent as a number must be converted. `IImageDriver.FromStream` returns `Result<IImageWrapper>`, and both `FromFile` and `FromStream`
  fail with "Not a valid image." instead of throwing. `IImageWrapper` is `IDisposable`, so dispose
  each wrapper (including the one `ApplyMask` returns) to free its memory. The Skia driver now
  brings the Linux native library, so apps no longer need to add it. Publish with `-r <rid>`
  (e.g. `-r linux-x64`): a publish without one copies SkiaSharp's native library for every
  platform, about 470 MB, against about 12 MB for one.
- **WordPress:** `AddWordPressInstance(...).Using<TWp, TWpConfig>()` no longer registers
  `IDbClient`, `IAdapter`, `ITypeMapper` or `ICacheService` for the whole app; each WordPress
  instance gets its own cached MySQL client, and query caching is no longer switched on for other
  databases. Apps that resolved `IDbClient` or `IAdapter` from WordPress's registration must register
  them themselves (`AddData<TDb, TDbClient, TAdapter>()`). `DapperAdapter`'s mapper and cache
  are now optional: DI uses the Dapper type mapper and no cache for whichever is not registered.
- **Query cache:** `QueryCacheSeconds` set to a whole number of minutes now caches (it was silently
  off), and keys include a hash of the connection string, so existing distributed cache entries
  are not reused.
- **Auth emails:** emails are now stored and looked up trimmed and lower case. On PostgreSQL and
  SQLite, existing mixed-case emails no longer match, so lowercase them before upgrading - this
  can't be undone, so it is a one-off step rather than a migration:
  PostgreSQL `UPDATE auth.user SET user_email = LOWER(TRIM(user_email));`,
  SQLite `UPDATE "auth.user" SET "user_email" = LOWER(TRIM("user_email"));`. If two accounts differ
  only by case the unique constraint makes the update fail: merge or remove one first. SQLite's
  `LOWER` only changes A-Z, so afterwards list the emails with other letters,
  `SELECT "user_email" FROM "auth.user" WHERE "user_email" GLOB '*[^ -~]*';`, and lowercase any
  capitals left in them by hand (e.g. `josÉ@example.com` to `josé@example.com`), or those users
  can't sign in. MySQL needs nothing (its column ignores case).
- **Auth data:** the Auth database client is always built with no query cache, including when it is
  also the main `IDbClient` (`useAuthDbClientAsMain`).
- **Logging:** failed sign ins log the reason at Warning and the attempt at Information (both were
  Error). Query parameter values are no longer logged - neither in adapter query errors nor in the
  Verbose query log, which now has the query type, return type and query only.
- **PostgreSQL:** `PostgreSqlDbClient` takes an optional `ICacheService`, so `AddDataQueryCache()`
  now caches PostgreSQL queries.
- **Config schema:** `azure:dataProtection` is removed (it was never used: nothing called
  `AddDataProtection()`), and `azure` allows no unknown keys, so delete that section from
  `jeebsconfig.json`. `DataProtectionConfig` and `AzureConfig.Verification` are gone.
- **Webhooks:** `IWebhookMessage.Fields` (unused since C13) and `UnknownMessageLevelException`
  (never thrown) are removed.
- **Data:** `Jeebs.Data.Db.LogQuery` is removed (only its test called it); `Data.Common` databases
  keep their own `LogQuery`.
- **Config:** `AzureConfig.Redirections` is renamed `KeyVault` (#673); it was never bound, so
  `azure:keyVault` settings now take effect.
- **Strings:** `ReplaceNonLetter()` (no replacement argument) now removes digits and underscores
  too, like the overload that takes one (#673).
- **WordPress:** `WpCommentEntity.AuthorIsSubscribed` and `CommentsTable.AuthorIsSubscribed` are
  removed: `comment_subscribe` is a plugin column, not WordPress core (#677).
- **WordPress:** `WpOptionEntity.IsAutoloaded` and `OptionsTable.IsAutoloaded` are removed (#677).
  `BooleanTypeHandler` is now registered by `WpDb`, so - as Dapper handlers are global - it reads
  booleans for every database in the app: real booleans and numbers read as before, and text reads
  true only for `1` / `y` / `yes` / `true` (any case). Its `SetValue` writes the boolean as it is,
  instead of `"1"` / `"yes"` / `"Y"` by column name (Dapper never sets `SourceColumn`, so that only
  ever worked in its tests).

---

# Seventh audit — 2026-12-01 (v10.0.0-beta.8)

Items G1–G6 (F1–F6 in its report), phases 23–24. Checked against the earlier audits, git history and the code
on 2026-12-01: nothing in it was fixed by #673, #675 or #677. Must fix: G1. Should fix: G2, G3.
Nice to have: G4, G5, G6.

Checked and dropped from the report: sign-in rate limiting (Won't do above); the "unused"
`System.Threading.RateLimiting` reference in `Jeebs.Data.Clients.SqlServer.csproj` (it pins the
version `Microsoft.Data.SqlClient` 8.0.0 pulls in - #590); query cache staleness (auth is never
cached since E2 / E11, and other data is stale for at most `QueryCacheSeconds` by design); a cache
stampede on expiry (the cache is off by default); and the sample image controller doing its work
on every request (sample only, size already capped in D14). `ChangeUserPasswordAsync` returning
`Ok(false)` for an old version is documented ("whether or not the password was changed"), so it
is not an item.

## Phase 23 — auth (G1, G2, G4) — #688

- [ ] **G1 Sessions are never checked against the database** — `src/Jeebs.Mvc.Auth/AuthBuilder.cs:80`,
  `src/Jeebs.Mvc.Auth/Functions/AuthF/AuthF.CreateCookieAsync.cs:27`, `AuthF.GetPrincipalAsync.cs`
  `WithCookie()` sets only the login and denied paths, so the cookie is trusted until it expires: 28
  days idle, and for ever while the user is active (sliding expiration renews it). Disabling a user
  or changing their password doesn't end their sessions - E2 / E11 fixed this at sign-in only.
  `ChangeUserPasswordAsync` also skips the `IsEnabled` check `ValidateUserAsync` makes, so a disabled
  user who is still signed in can change their password.
  Fix: add the user's `Version` as a claim in `GetPrincipalAsync` (any update - password, enabled -
  bumps it), and in `WithCookie()` set `opt.Events.OnValidatePrincipal` to re-read the user's version
  and `IsEnabled` (`IAuthDataProvider` from `context.HttpContext.RequestServices`), calling
  `RejectPrincipal()` and signing out when either changed or the claim is missing. Add
  `if (!x.IsEnabled) return UserNotEnabled(...)` to `ChangeUserPasswordAsync`.
  `GetPrincipalAsync` takes an `AuthUserModel`, which has no `Version` (only `AuthUserEntity` does):
  add it to the model or read it there. Every versioned update bumps it, including a user editing
  their own name and the password rehash at sign in (`ValidateUserAsync`), so after a user's own
  update the cookie must be issued again or they are signed out. `UpdateLastSignInAsync` runs its
  own SQL and doesn't bump it.
  **Investigate first:** a query per request may be too much - if so, check only when the ticket is
  older than a few minutes. JWTs keep relying on `ValidForHours` (1 hour by default) - `JwtHandler`
  has no database access and the tokens are short-lived.
  **Breaking:** existing cookies have no version claim, so everyone signs in once more.
  Test: a principal whose version no longer matches, whose user is disabled, or with no version
  claim, is rejected; a matching one is kept.
- [ ] **G2 Password change has one test** — `tests/Tests.Jeebs.Auth.Data/_/AuthDataProvider/ChangeUserPasswordAsync_Tests.cs`
  Only the empty-password case is tested. Fix: a test per branch - passwords don't match, same as
  old, wrong current password, old version (`Ok(false)`), disabled user (G1) and success.
- [ ] **G4 Sign in reads the user twice** — `src/Jeebs.Mvc.Auth/Functions/AuthF/AuthF.ValidateUserAsync.cs:27-29`
  `auth.ValidateUserAsync` reads the user, then `RetrieveUserAsync` reads it again plus its roles:
  three reads and a write per sign in where two reads would do. Fix: have validation return the
  user and load only the roles after it. The user it returns must carry the version after any
  rehash, or G1 signs them out on their next request. May change `IAuthDataProvider.ValidateUserAsync`'s
  return type - **breaking** if so. Do after G1.

## Phase 24 — data clients and small fixes (G3, G5, G6)

- [ ] **G3 CRUD queries copied into five clients** — `src/Jeebs.Data.Clients.*/…Queries.Crud.cs`
  Each file is about 107 lines (SQL Server 101); against PostgreSQL, SQLite differs by 2 diff lines,
  MySQL 8, Rqlite 14, SQL Server 18. C5 had to change 15 places across all five. Fix: move the shared
  queries into `src/Jeebs.Data/DbClient.StandardQueries.cs` (its methods are abstract today) as
  virtual defaults, and keep only the differences in each client (the insert's id: `LASTVAL()`,
  `last_insert_rowid()`, SQL Server's `OUTPUT`; terminators). The clients' expected-SQL tests must
  pass unchanged. About -380 lines.
- [ ] **G5 Null custom field value throws** — `src/Jeebs.WordPress/Query/PostsPartsBuilder.cs:255`
  `value.ToString()` throws on a null `value`; #627 covered a `ToString()` that returns null, not a
  null value. Nullable is on and `value` is `object`, so a caller gets a warning first. Fix:
  `value?.ToString()`. Test: a null value is skipped like `NullString`.
- [ ] **G6 Open test actions in the sample auth controller** — `apps/AppMvc/Controllers/AuthController.cs:33, 48, 61, 74, 93`
  `InsertTestData` (creates a user with password "fred" and roles), `ShowUser`, `ShowUserByEmail`
  and both `UpdateUser`s need no sign in. No workflow deploys `AppMvc`, but anyone copying it gets
  them. Fix: `[Authorize]` on each of those actions, and `InsertTestData` returning 404 outside
  Development - or delete the test-only actions. Not `[Authorize]` on the class: it inherits
  `Jeebs.Mvc.Auth.Controllers.AuthController`, which has no `[AllowAnonymous]`, so sign in itself
  would need a sign in.

---

# Sixth audit — 2026-11-29 (v10.0.0-beta.8)

Items F1–F5 match the audit report. F6–F9 were left out of the report as too small, then done
anyway. Covered what earlier audits skipped: WordPress tables, entities and enums, `Data.Testing`,
and the sample apps other than `AppMvc` / `AppConsoleWp`. Must fix: F1, F2. Should fix: F3, F4, F9.
Nice to have: F5–F8.

Phases 21 and 22 share one issue / branch, #677.

## Phase 21 — WordPress entities (F1, F2, F5, F6) — #677

- [x] **F1 Comments, options and links can't be read** — `src/Jeebs.WordPress/TypeHandlers/BooleanTypeHandler.cs`,
  `Entities/WpCommentEntity.cs`, `WpOptionEntity.cs`, `WpLinkEntity.cs`
  `IsApproved`, `IsAutoloaded` and `Visible` (and `AuthorIsSubscribed` until F2) are `bool`, but WordPress stores
  them as text (`"1"`, `"spam"`, `"yes"`, `"on"`, `"Y"`). `BooleanTypeHandler` was written for this
  but is never registered, so Dapper fails with "Error parsing column (autoload=yes - String)" (checked
  against Dapper in a scratch program). Registering it as it was is not the fix: Dapper handlers are
  global, and it read a real `true` (PostgreSQL / SQL Server `bool` / `bit`) as `false` for every
  database in the app (also checked). **Breaking.**
  Done: kept the `bool`s. `BooleanTypeHandler` now returns real booleans as they are, numbers as
  non-zero, and text as true only for `1` / `y` / `yes` / `true` - so `spam` and `trash` comments are
  not approved - and `WpDb` registers it. `SetValue` writes the boolean as it is (Dapper never sets
  `SourceColumn`, so the old by-column mapping only worked in tests). `IsAutoloaded` is no longer
  mapped: it means nothing to the WordPress library, and `autoload` has five values since 6.6.
- [x] **F2 Comments map a column WordPress doesn't have** — `src/Jeebs.WordPress/Tables/CommentsTable.cs`,
  `Entities/WpCommentEntity.cs`
  `comment_subscribe` comes from the old Subscribe to Comments plugin, not core, so a query that
  selects every comment property (e.g. `RetrieveAsync<TC>`) fails on a standard site with "Unknown
  column 'comment_subscribe'" (not run against a real site). Fix: delete `AuthorIsSubscribed` from
  the table and the entity. **Breaking.**
  Done: also removed `comment_subscribe` from `BooleanTypeHandler`'s Y / N columns and its two test rows.
- [x] **F5 Private, scheduled and trashed posts read as drafts** — `src/Jeebs.WordPress/Enums/PostStatus.cs`
  `Parse` only knows `publish`, `inherit`, `pending`, `draft` and `auto-draft`, and falls back to
  `Draft`. Querying with `new PostStatus("future")` works, but each post comes back with
  `Status == Draft`. Fix: add `Private`, `Future` and `Trash` and list them in `Parse`. Done.
- [x] **F6 Missing comment and post types** — `src/Jeebs.WordPress/Enums/CommentType.cs`, `PostType.cs`
  `comment` (normal comments since WordPress 5.5) and `trackback` read as `Blank`; newer core post
  types read as `Post`. Done: added `CommentType.Comment` / `Trackback`, and `PostType.CustomCss`,
  `CustomizeChangeset`, `OEmbedCache`, `UserRequest`, `Block`, `Template`, `TemplatePart`,
  `GlobalStyles`, `Navigation`, `FontFamily`, `FontFace`.

## Phase 22 — Data.Testing, samples and attachments (F3, F4, F7, F8, F9) — #677

- [x] **F3 `AssertWhere` passes when the value is null** — `src/Jeebs.Data.Testing/Query/FluentQueryHelper.AssertWhere.cs`
  When the actual value is `null` it only checks `Assert.Null(actualValue)`, which is always true,
  so code calling `.Where(x => x.Name, Compare.Equal, null)` passes a test expecting `"bob"`. Fix:
  always call `AssertEqual(expectedValue, actualValue)`, and add the missing test (actual null,
  expected not null).
  Done: tests for both null, and for null when a value was expected.
- [x] **F4 `AssertWhereIn` / `AssertWhereNotIn` reject a list** — `FluentQueryHelper.AssertWhereIn.cs`,
  `FluentQueryHelper.AssertWhereNotIn.cs`
  `WhereIn` takes `IEnumerable<TValue>`, but the helpers require the argument to be exactly
  `TValue[]`, so code passing `ids.ToList()` fails "Expected type 'Int64[]' but value was type 'List`1'"
  even when the values match. Fix: compare the values, not the collection type, plus a test with a `List`.
  Done: any `IEnumerable<TValue>` is copied to an array before the existing `AssertEqualType` check,
  so a different type (e.g. a single value) still fails as before.
- [x] **F7 `AssertSort` is unlike the other helpers** — `FluentQueryHelper.AssertSort.cs`
  It used xUnit's `Assert.Collection`, so a wrong property or order failed with a `CollectionException`
  instead of the helper's own exception. Done: uses `AssertCollection`, with tests for a wrong
  property (`PropertyExpressionException`) and order (`EqualTypeException`).
- [x] **F8 `AppService` holds up startup** — `apps/AppService/App.cs`
  `StartAsync` waited for console input, so the host didn't finish starting until you typed. Done:
  it is a `BackgroundService` that logs each line typed until the app stops.

- [x] **F9 `PostAttachment.Info` loses its metadata on a round trip** — `src/Jeebs.WordPress/Entities/PostAttachment.cs`
  It stored the raw PHP `_wp_attachment_metadata` and turned it into JSON on every read. A JSON round
  trip (`a with { Info = a.Info }`, or caching and restoring a model) stored JSON where PHP was
  expected, and `PhpF.Deserialise` returns an empty string for anything that isn't PHP, so the next
  read returned `""`. Done: converted once when set, and a value that is already JSON (starts with
  `{` or `[`) is kept. Not set, it is `{}` as before. Tests for a copy and a JSON round trip.

---

# Fifth audit — 2026-11-21 (v10.0.0-beta.2)

Items are numbered E1–E9 to match the audit report, plus E10 found while checking it and E11–E12 found in the Phase 18 review, and E13 raised during Phase 19.
Must fix: E1, E2, E10. Should fix: E3–E7, E11. Nice to have: E8, E9, E12, E13. Left out as too small: Slack's 3,000-character section limit, the ignored PNG
`quality` argument, and casing variants filling the `Enumerated` parse cache.

## Phase 18 — query cache (E1, E2, E6, E10) — #654

- [x] **E1 Cache off for whole minutes** — `src/Jeebs.Data.Common/DistributedCacheService.cs:26`
  `relativeExpiration.Seconds == 0` checks only the seconds part (0–59), so 60, 120, 300 or 3600
  seconds never cache, and a negative value gets past the check and throws when the entry is stored.
  Fix: `if (relativeExpiration <= TimeSpan.Zero)`. Test under E6.
- [x] **E2 WordPress turns the cache on for every database** —
  `src/Jeebs.WordPress/Extensions/ServiceCollection/ServiceCollectionExtensions.AddWordPressInstance.cs:57-60`
  `Using` registers `IDbClient`, `IAdapter` and `ICacheService` for the whole app (last registration
  wins), so the auth database's `DapperAdapter` caches user lookups too: after a password change the
  old password keeps working, and a disabled user can still sign in, until the entry expires. With
  `WithData(false)` the app's main `IDbClient` also becomes WordPress's MySQL client.
  Fix: build the WordPress `MySqlDbClient` in `Using` with its own
  `DapperAdapter(DapperTypeMapper.Instance, <cache service>)`, pass it to `TWp` through a factory
  registration, and remove the three global registrations. Test: an app with WordPress and
  `AddData` resolves `NullCacheService` for `ICacheService`. **Breaking** for apps that relied on
  the global `IDbClient` / `IAdapter` WordPress registered. Removing them left auth's
  `DapperAdapter` unresolvable (nothing else registers `ITypeMapper`, and `AppMvc` already failed
  this way), so `DapperAdapter`'s constructor parameters are now optional: DI uses the Dapper
  mapper and no cache for whichever is not registered. (A public parameterless constructor was tried
  first, but DI then dropped a registered cache or mapper when only one of the two was registered.)
- [x] **E6 Tests for the cache path** — `DistributedCacheService`, `DapperAdapter`
  Neither has a test (`Tests.Jeebs.Data.Adapters.Dapper` only tests type handlers). One test with
  a `MemoryDistributedCache`: call twice with `TimeSpan.FromMinutes(1)`, `fetch` runs once - it
  fails before E1.
- [x] **E10 Cache key shared across databases** — `src/Jeebs.Data.Common/DistributedCacheService.cs:32`
  (found while checking E1/E2) The key is `{query}:{param}`, so two databases sharing a cache - e.g.
  `AppConsoleWp`'s "bcg" and "usa" WordPress instances - get each other's results for the same query.
  Fix: `DapperAdapter` prefixes the query with a hash of the connection string (a hash so passwords
  never reach a Redis key). Test: same query on two connection strings runs `fetch` twice.

E1 must not ship without E2: fixing E1 alone turns caching on for apps that set a whole-minute
`QueryCacheSeconds`, which with WordPress registered includes the auth database.

## Phase 19 — auth and logging (E3, E4, E5, E11, E12) — #655

- [x] **E3 Email case matters on PostgreSQL and SQLite** — `src/Jeebs.Auth.Data/AuthUserRepository.cs:52, 63`
  MySQL's column is `utf8_general_ci`; PostgreSQL `text` and SQLite `TEXT` compare exactly, so
  `Ben@Example.com` can't sign in as `ben@example.com`, and two accounts can share an address.
  Fix: `email.Trim().ToLowerInvariant()` in `CreateAsync` and `RetrieveAsync(string email)`.
  **Investigate first:** existing mixed-case rows need lowercasing (and checking for duplicates)
  before the change, or those users can't sign in. **Breaking.**
  Done: lowercasing existing rows can't be undone, so it is a one-off SQL step in the breaking
  changes list rather than a migration (it fails on case-only duplicates, so nothing is merged
  silently).
- [x] **E4 Password hashes in error logs** — `src/Jeebs.Data.Adapters.Dapper/DapperAdapter.cs:98`
  `{@Param}` writes out every property of the parameter, which for user updates is the
  `AuthUserEntity` with its `PasswordHash`. A failed password change or rehash that the caller
  logs sends the hash to Seq, files or Slack. Fix: drop `{@Param}` and keep `{Query}` (parameters
  are already logged at Verbose before the query runs).
- [x] **E5 Each wrong password logs two errors** — `src/Jeebs.Mvc.Auth/Functions/AuthF/AuthF.DoSignInAsync.cs:61, 82`
  The validation failure and `Log.Err("Unknown username or password…")` are both Error, so with a
  Slack sink at Error 1,000 guesses send 2,000 alerts (rate limiting is won't do). Fix: log both at
  Information (or Warning).
  Done: the reason at Warning (it may be a database error), the attempt at Information.
- [x] **E11 Auth lookups cached when the app turns on the query cache** —
  `src/Jeebs.Data.Common/Extensions/ServiceCollection/ServiceCollectionExtensions.AddDataQueryCache.cs:19`
  (found in the Phase 18 review) `AddDataQueryCache()` registers a caching `ICacheService` for the
  whole app, and the auth client's adapter is resolved from DI, so it caches user lookups too: the
  E2 problem (old password still works, disabled user can still sign in) without WordPress.
  Fix: build the auth client in `AddAuthData` with an adapter that never caches, as WordPress now
  builds its own client. Test: with `AddDataQueryCache()` registered, the auth client's adapter
  runs `fetch` on every query.
  Done: `UncachedServiceProvider` builds the client, answering `ICacheService` with
  `NullCacheService` and `IAdapter` with a new instance of the app's adapter type built through it.
- [x] **E12 Query cache never reaches PostgreSQL** — `src/Jeebs.Data.Clients.PostgreSql/PostgreSqlDbClient.cs:20`
  (found in the Phase 18 review) `PostgreSqlDbClient` builds its adapter with `new NullCacheService()`,
  so a PostgreSQL app that calls `AddDataQueryCache()` gets no caching and no warning. Decide with
  E11: either say so in the `AddDataQueryCache` XML doc, or take `ICacheService? cache = null` in
  the constructor (as `DapperAdapter` now does) - but only once E11 keeps auth uncached, or the
  PostgreSQL auth client starts caching user lookups.
  Done: the constructor takes `ICacheService? cache = null`; the auth client's implicit constructor
  passes none.

## Phase 20 — deletions and CI (E7, E8, E9, E13) — #656

- [x] **E7 Data protection settings never used** — `src/Jeebs.Apps/App.cs:95`,
  `src/Jeebs/Config/Azure/DataProtection/DataProtectionConfig.cs`
  `azure:dataProtection` is in the schema and loaded into options, but nothing calls
  `AddDataProtection()` or persists keys, so in a container keys are lost on every deploy and
  everyone is signed out. Fix: delete the class, its schema entry, the `Configure` line and its three
  test files - or, if a site needs it, wire it with
  `AddDataProtection().PersistKeysToAzureBlobStorage(...).ProtectKeysWithAzureKeyVault(...)`.
  **Breaking** if deleted.
  Done: deleted, plus the two unused `Azure.Extensions.AspNetCore.DataProtection.*` package versions.
- [x] **E8 Unused webhook pieces** — `src/Jeebs.Services.Webhook/IWebhookMessage.cs:27`,
  `src/Jeebs.Services.Webhook/Models/Message.cs:21`, `src/Jeebs.Services.Webhook/Exceptions/UnknownMessageLevelException.cs`
  Nothing reads `Fields` since C13; `UnknownMessageLevelException` is never thrown and sits in a
  stray `Jx.` namespace. Fix: delete all three. **Breaking.**
- [x] **E9 `Data.Db.LogQuery` only called by its test** — `src/Jeebs.Data/Db.cs:65`
  `Data.Common` has its own `LogQuery`, and Rqlite logs no queries. Fix: call it from the four
  Rqlite query methods, or delete it, `LogQueryTest` and `tests/Tests.Jeebs.Data/_/Db/LogQuery_Tests.cs`.
  Done: deleted (`WriteToLog` stays - `Data.Common`'s `LogQuery` uses it).
- [x] **E13 Superseded test runs keep going** — `.github/workflows/test.yml`
  (raised during Phase 19) A second push to a branch starts a new run while the first carries on,
  wasting minutes, and a PR can wait on a run for a commit that is no longer the tip. Fix: add
  `concurrency: { group: ${{ github.workflow }}-${{ github.ref }}, cancel-in-progress: true }` at
  the top level - safe because the workflow never runs on `main` or tags. Check that the Slack
  notify job in `bfren/dotnet`'s reusable workflow doesn't post on cancelled runs.
  **Blocked:** it does. `bfren/dotnet`'s `test.yml` runs `notify` with `if: always()`, which also
  runs when a run is cancelled, and `notify.yml` counts `cancelled` as failed, so every superseded
  run would post "Jeebs publish failed" to Slack. First change that job to `if: ${{ !cancelled() }}`
  in `bfren/dotnet` (it still reports failures, and stops reporting cancelled runs), then add the
  `concurrency` block here.
  Done: bfren/dotnet#2 changed `notify` to `if: ${{ !cancelled() }}`, then the `concurrency` block was added.

---

# Fourth audit — 2026-11-11 (v10.0.0-beta.2)

Items are numbered D1–D14 to match the audit report. Covered the parts earlier audits skipped:
WordPress beyond the query builder, `Services.Drawing` / Skia, and the `AppMvc` / `AppConsoleWp` samples.
D7 and D10 are in Won't do.

## Phase 16 — WordPress (D1, D2, D3, D4, D11 part, D12, D13)

- [x] **D1 Embed URLs written into HTML unescaped** — `src/Jeebs.WordPress/ContentFilters/Blocks/YouTube.cs:48`,
  `src/Jeebs.WordPress/ContentFilters/Blocks/Vimeo.cs:17`
  `Uri.ToString()` un-escapes, so `?x="><script>` comes back raw; Vimeo pastes `embed.Url` straight
  into `data-url="…"`. **Investigate first:** as an Author (no `unfiltered_html`), save an embed
  whose url is `https://vimeo.com/1" onmouseover="alert(1)` through the REST API, then read
  `post_content` from the database. kses runs over block attributes for those users, which removes
  tags but probably not a bare `"`. Editors and admins have `unfiltered_html` on single sites, so
  they can save anything. Fix either way (escaping output is cheap): `WebUtility.HtmlEncode` on the
  URL in both, and `uri.AbsoluteUri` instead of `uri` for YouTube. Test: a url containing `"` and
  `<` comes out encoded.
  Done (the video ID is encoded too). The WordPress check hasn't been run.
- [x] **D2 One bad embed URL throws for the whole query** — `src/Jeebs.WordPress/ContentFilters/Blocks/YouTube.cs:41`
  `YouTubeRegex` matches every `wp:embed` block, not only YouTube, and `new Uri(youTube.Url)` throws
  on a relative, empty or missing url (`UriFormatException` / `ArgumentNullException`). Nothing
  catches it. **Investigate first:** search real `post_content` for `wp:embed` blocks with no `"url"`
  or a relative one (old `core-embed/*` blocks, imports, REST writes skip the editor). Fix:
  `if (!Uri.TryCreate(youTube.Url, UriKind.Absolute, out var uri)) return;`. Test: a block with
  `"url":"youtu.be/abc"` is left unchanged.
  Done, tested with relative, empty and missing urls. The content search hasn't been run.
- [x] **D3 Only the first WordPress instance registers its custom types** — `src/Jeebs.WordPress/Wp.cs:111`
  `Init<WpConfig>` should be `Init<TConfig>`, otherwise `WpBcg` and `WpUsa` share one key and only
  the first resolved runs `RegisterCustomPostTypes` / `RegisterCustomTaxonomies`. Test (part of D11):
  two `Wp` subclasses with different config types both have their `Register…` methods called.
  Done: `tests/Tests.Jeebs.WordPress/_/Wp/Constructor_Tests.cs`, which failed before the fix.
- [x] **D4 `WpDb` resets every Dapper type handler** — `src/Jeebs.WordPress/WpDb.cs:97`
  `ResetTypeHandlers()` deletes handlers other databases in the same app added (Guid, JSON, lists),
  and can race with a query on another request. WordPress doesn't need them, but a multi-db app does.
  Fix: delete the line; the WordPress handlers are added straight after it.
- [x] **D12 `SetMeta` scans all meta rows per post** — `src/Jeebs.WordPress/Functions/QueryPostsF.SetMeta.cs:32`
  Fix: `var byPost = postsMeta.ToLookup(m => m.PostId);` once, then filter `byPost[post.Id]`.
  Existing `SetMeta` tests cover it.
- [x] **D13 Attachment query selects `Url` twice** — `src/Jeebs.WordPress/Functions/QueryAttachmentsF.GetQuery.cs:34`
  The `guid` column is overwritten by the `CONCAT` one on line 36. Delete line 34 and update the
  expected SQL in the `GetQuery` tests.

## Phase 17 — images (D5, D6, D8, D9, D11 part, D14)

- [x] **D5 Remove unsupported image formats** — `src/Jeebs.Services.Drawing/ImageFormat.cs`,
  `src/Jeebs.Services.Drivers.Drawing.Skia/Extensions/…/ImageFormatExtensions…cs:19-26`
  Skia only encodes JPEG, PNG and WebP; `Encode` returns null for the rest and `Save` throws a
  `NullReferenceException`. Fix: remove `Bmp`, `Gif` and `Ico` (keep `Jpeg = 3`, `Png = 4` so stored
  values don't change) and their switch arms. Update the `GetEncodedImageFormat` tests. **Breaking.**
  Done. There were no `GetEncodedImageFormat` tests, so they are new (see D11).
- [x] **D6 Invalid image data throws** — `src/Jeebs.Services.Drivers.Drawing.Skia/ImageDriver.cs:25, 33`
  `SKImage.FromEncodedData` returns null for a non-image. Fix: return
  `R.Fail("Not a valid image.")` when it is null, and make `FromStream` return
  `Result<IImageWrapper>` like `FromFile`. Test: a text file / stream fails. **Breaking.**
- [x] **D8 Resizing uses nearest-neighbour sampling** — `src/Jeebs.Services.Drivers.Drawing.Skia/ImageWrapper.cs:80`
  `new()` sampling options mean no smoothing. Fix:
  `new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear)`; drop the `IsAntialias` paint
  if it no longer does anything.
  Done; the paint is gone (`IsAntialias` only affects shape edges). The test checks that halving
  1px black / white stripes gives grey, and fails (pure black) with the old `new()`.
- [x] **D9 Image wrappers can't be disposed through the interface** — `src/Jeebs.Services.Drawing/IImageWrapper.cs:9`
  Native bitmaps wait for the finaliser. Fix: `IImageWrapper : IDisposable` (base `ImageWrapper`
  gets an abstract or virtual `Dispose`), and dispose both wrappers in `AppMvc`'s `ImageController`. **Breaking.**
  Done with an abstract `Dispose`.
- [x] **D11 Tests for the image code** — new `tests/Tests.Jeebs.Services.Drawing` (register in the
  `.slnx` under `/tests/`) for `ImageF.CalculateNewSize` / `CalculateMask` (e.g. 400×200 into
  100×100), and a new `Tests.Jeebs.Services.Drivers.Drawing.Skia` for D5, D6 and D8 (neither project exists yet). The `Wp` test is under D3.
  Done: 6 + 11 tests, under new `/tests/.Services/` and `/tests/.Services/.Drivers/` solution folders.
  SkiaSharp ships no Linux native library, so CI (Ubuntu) couldn't run them, and nor could any app on
  a Linux server. The driver now references `SkiaSharp.NativeAssets.Linux.NoDependencies` (no
  fontconfig needed, as nothing draws text), which brings glibc, musl and ARM builds.
- [x] **D14 Sample image controller** — `apps/AppMvc/Controllers/ImageController.cs:15, 25`
  Content type `image/jpg` for PNG bytes, a hard-coded `Q:\` path, and unbounded `width` / `height`
  from the query string (`100000 × 100000` tries ~40 GB). Fix: `"image/png"`, the path from config,
  and cap both sizes (e.g. 4000) before `ApplyMask`.
  Done: `ImagePath` in `appsettings.Development.json`, 400 Bad Request outside 1–4000 (both sides
  required - with one at 0 the other is worked out from the image, so the cap wouldn't hold).
- [x] **D15 Managed image driver** — new `src/Jeebs.Services.Drivers.Drawing.Stb`
  SkiaSharp's native libraries add ~470 MB to a publish without `-r`. The Stb driver has no native
  code: `StbImageSharp` (MIT / Unlicense) reads, `StbImageWriteSharp` (public domain) writes JPEG and
  PNG, and `PixelF.Resize` crops and resizes with a two-pass tent filter (bilinear when enlarging,
  area-weighted when shrinking, colour weighted by alpha). Skia applies EXIF orientation and stb
  doesn't, so `PixelF.GetOrientation` / `Orient` do it; all eight orientations match the Skia driver.
  About 4× slower than Skia: ~195 ms against ~49 ms for a 6000×4000 JPEG to a 400×300 thumbnail
  (Apple Silicon, Release). 31 tests in `tests/Tests.Jeebs.Services.Drivers.Drawing.Stb`.

---

# Third audit — 2026-11-08 (v10.0.0-beta.1)

Items are numbered C1–C14 so they don't clash with the first audit (#1–#16) or the second (B1–B12).
Must fix: C1–C5. Should fix: C6–C11. Nice to have: C12–C14.

## Phase 12 — data query correctness (C1, C2, C5, C10, C11)

- [x] **C1 `CountAsync` ignores query errors** — `src/Jeebs.Data/Repository/FluentQuery.Count.cs:11`
  A bad column alias goes into `Errors`, which `QueryAsync` checks but `CountAsync` doesn't, so it
  runs `SELECT COUNT(*)` over the whole table. Fix: copy `QueryAsync`'s two guards (errors, no
  WHERE) to the top of `CountAsync`. Test: bad alias returns a failure. Done.
- [x] **C2 Empty IN list stops filtering** — `src/Jeebs.Data/Repository/FluentQuery.Where.cs:76-118`,
  `src/Jeebs.Data/Functions/DataF.GetWhereAndParameters.cs:73-92`
  `WhereId()` / `WhereIn(empty)` / `WhereNotIn(empty)` return `Unchanged()`, and an `In` whose
  value isn't a list is dropped, so other filters return all their rows instead of none. Fix: in
  `GetWhereAndParameters`, an empty list adds `1 = 0` for `In` and nothing for `NotIn`; remove the
  `values.Any()` / `ids.Length` short-cuts. Update `WhereIn_Tests` / `WhereNotIn_Tests` /
  `WhereId_Tests`, which assert the old behaviour. **Breaking.**
  Done, except `WhereNotIn(empty)` keeps its short-cut (NOT IN an empty list is every row, so
  skipping it is already right). A non-list `In` / `NotIn` value is now a list of one.
- [x] **C5 Guid IDs break CRUD** — `= {id}` in `src/Jeebs.Data.Clients.*/…Queries.Crud.cs` (15 places)
  The ID is pasted into the SQL, so a `GuidId` gives `WHERE "id" = 3fa85f64-…` (syntax error).
  Fix: `= {GetParamRef("Id")}`; `Repository.RetrieveAsync` passes `new { Id = id.Value }`
  (update and delete already pass the model). Update each client's expected-SQL tests.
  Done (`@Id` via `nameof(IWithId.Id)`). Checked Guid retrieve / update / delete against a real
  SQLite file with a scratch program. The now-unused `id` parameter of `GetRetrieveQuery` /
  `GetUpdateQuery` / `GetDeleteQuery` is removed (**breaking** for callers of `IDbClient`).
- [x] **C10 Delete the unused predicate query builder** — `src/Jeebs.Data/DbClient.CustomQueries.cs:35-68`,
  `src/Jeebs.Data/IDbClient.cs` (`GetQuery<TEntity, TModel>`), `src/Jeebs.Data/Functions/DataF.ConvertPredicatesToColumns.cs`
  No caller in `src` or `apps`; it skips unknown aliases and gives `WHERE ;` with no predicates.
  Delete both `GetQuery` overloads, `GetQueryTest`, `ConvertPredicatesToColumns`, its tests and the
  mock setups in the two `Repository/_Setup.cs`. About -115 lines. **Breaking.** Done.
- [x] **C11 Merge the two paged queries** — `src/Jeebs.Data.Common/Db.QueryAsync.cs:67-85`,
  `src/Jeebs.Data.Clients.Rqlite/RqliteDb.QueryAsync.cs`
  Same count → paging → page logic in both. Move one copy into `Jeebs.Data.Db` on top of the
  abstract `QuerySingleAsync` / `QueryAsync`; keep the transaction overload in `Data.Common`.
  Done: a protected `Db.QueryAsync(page, parts, count, items)` runs it; the paged
  `QueryAsync` is now virtual, and `Data.Common` passes its transaction through. Tests in
  `tests/Tests.Jeebs.Data/_/Db/QueryAsync_Tests.cs`.

## Phase 13 — auth and web (C4, C7, C8, C9, C12)

- [x] **C4 Sign-out redirects to nowhere** — `src/Jeebs.Mvc.Auth/Controllers/AuthController.cs:66`
  `Url.Action("Auth", "SignOut")` has action and controller swapped, so it is always null.
  Fix: `Url.Action("SignIn", "Auth")`. Test: the redirect is not empty.
- [x] **C7 Redirects trust the Host header** — `src/Jeebs.Apps.Web/Middleware/RedirectExactMiddleware.cs:64-68`
  The 301 target is built from `req.Host`, so `Host: evil.example` gets a cached permanent redirect
  to another site. Fix: `context.Response.Redirect(redirectTo, permanent: true)`.
- [x] **C8 Authorization header logged in full** — `src/Jeebs.Mvc.Auth/Functions/HttpF/HttpF.GetToken.cs`
  A non-Bearer header (e.g. `Basic` with a username and password) goes into the log.
  Fix: drop `{Header}` from the failure message. Update `GetToken_Tests` if it checks the args.
- [x] **C9 Wrong password shows no message** — `src/Jeebs.Mvc.Auth/Functions/AuthF/AuthF.DoSignInAsync.cs:78-84`,
  `src/Jeebs.Mvc.Auth/Controllers/AuthController.cs:93`
  The comment says an alert is added but none is, and `SignIn()` shows a new empty model.
  Fix: in the `TryAgain` branch add an error alert ("Unknown email or password.") and return
  `View(model with { Password = string.Empty })`.
- [x] **C12 Sign-out works from a GET** — `src/Jeebs.Mvc.Auth/Controllers/AuthController.cs:104`
  Any site can sign users out with an `<img>` tag. Fix: `[HttpPost, ValidateAntiForgeryToken]`;
  change `apps/AppMvc/Views/Auth/Index.cshtml` to a form. **Breaking.**

## Phase 14 — calendar output (C3, C14)

- [x] **C3 Calendar text not escaped, lines end with LF** — `src/Jeebs.Calendar/VCalendar.cs:89-91`,
  `src/Jeebs.Calendar/Extensions/StringBuilder/StringBuilderExtensions.AppendMax75.cs`
  Newlines, `;` and `,` in summary / description / location break the `.ics`, and `AppendLine`
  writes `\n` on Linux where RFC 5545 needs `\r\n`. Fix: one escape helper (`\` → `\\`, `;` → `\;`,
  `,` → `\,`, newline → `\n`) on the three fields; write `\r\n`. Test: a description with a
  newline and a location with a comma.
  Done (`VCalendar.Escape`, `Escape_Tests`). `Escape` also treats a null field as empty, so an event
  with no location writes `LOCATION:` as before instead of throwing.
- [x] **C14 Lines folded by characters, not bytes** — same `AppendMax75`
  RFC 5545 folds at 75 octets; accented text makes longer lines and a split can cut an emoji.
  Fix: fold by UTF-8 byte count without splitting a rune. Test with accents and an emoji.
  Done: 74 bytes of text per line (each folded line starts with a space), so ASCII output is
  unchanged. `AppendMax75_Tests` covers accents, an emoji at the fold and a mixed string.

## Phase 15 — dependencies and small fixes (C6, C13)

- [x] **C6 AGPL dependency in an MIT library** — `src/Jeebs.Config/ConfigValidator.cs`,
  `Newtonsoft.Json.Schema` 4.0.2 in `Directory.Packages.props`
  The package is AGPL-3.0 or paid, and every `Jeebs.Apps` app pulls it in. Fix: switch to an
  MIT-licensed validator (e.g. `JsonSchema.Net`), only used in this file. Check the existing
  config tests still pass against the same schema.
  Done with NJsonSchema 11.6.1: JsonSchema.Net 9.x ships under a maintenance-fee EULA, and 8.0.5
  (the last plain MIT release) is frozen. NJsonSchema can't resolve refs into nested `definitions`,
  so they are flattened. There were no validator tests; `Validate_Tests` was written against the
  old validator first (valid, invalid, comments / trailing commas, every sample app config).
- [x] **C13 Webhook failure details thrown away** — `src/Jeebs.Services.Webhook/WebhookDriver.cs` (`Send(FailureValue)`)
  It puts the exception in `Fields`, but the Slack driver (the only one) uses only `Content` and
  `Level`. Fix: drop `Fields` there and append `e.Message` to `Content`.
  Done: `Content` gets the exception type and message on a new line. No test - there is no
  `Tests.Jeebs.Services.Webhook` project.

---

# Second audit — 2026-11-07 (v10.0.0-beta.1)

Covers the folders the first audit skipped: `Apps.Web`, `Mvc`, `Mvc.Auth`, `Logging.Serilog`,
`Services`, webhook/Slack, the WordPress query builder and attachments, and spot checks of core
`Jeebs`. Items are numbered B1–B12 so they don't clash with the first audit's numbers.
Must fix: B1–B5. Should fix: B6–B9. Nice to have: B10–B12.

## Phase 8 — web app pipeline (B1, B5, B6, B9) — issue #624

- [x] **B1 MvcApp skips the base setup** — `src/Jeebs.Apps.Web/MvcApp.cs:262`
  `MvcApp.Configure` never calls `base.Configure` (lost in `7c79715a`, the .NET 6 move). So
  `MvcApp` / `ApiApp` / `RazorApp` get no request logging, site verification, exception handler,
  status-code pages (`ErrorController` is never reached) or HSTS.
  Done: the start of `WebApp.Configure` (logging, verification, exception handling, security
  headers) moved into a protected `ConfigureStart`, which `MvcApp.Configure` now calls first.
  `WebApp.Configure` keeps its auth step for plain `WebApp`s; `MvcApp` still runs `ConfigureAuth`
  once, after `UseRouting`.
- [x] **B5 Request logging swallows exceptions** — `src/Jeebs.Apps.Web/Middleware/LoggerMiddleware.cs:71`
  It logs a 500 and doesn't rethrow, so a crash in `ApiApp` (no exception handler) returns an
  empty 200. Done: `throw;` after the log line.
- [x] **B6 Error pages are sent as HTTP 200** —
  `src/Jeebs.Mvc/Extensions/MvcController/MvcControllerExtensions.ExecuteErrorAsync.cs:43`
  Done: `@this.Response.StatusCode = status;` before `return @this.View(...)`.
- [x] **B9 Test:** new `Tests.Jeebs.Apps.Web` with `MvcApp_Tests.Configure_Tests` (a
  Production `MvcApp` on Kestrel: an endpoint that throws returns 500 with the `/Error` body) and
  `LoggerMiddleware_Tests.InvokeAsync_Tests` (rethrows). Both fail without the B1 / B5 fixes.

## Phase 9 — encoding and secrets (B2, B4, B10) — issue #626

- [x] **B2 XSS in paging links** — `src/Jeebs.Mvc/TagHelpers/PagingTagHelper.cs:80`
  `Query` (the search text) goes into the HTML unencoded via `AppendHtml`. Fix:
  `Uri.EscapeDataString(Query)`, and HTML-encode `Url`. Add a test with `"><script>`.
  Done (`QueryPrefix` is escaped too); test in `tests/Tests.Jeebs.Mvc/_/PagingTagHelper/`.
- [x] **B4 Webhook errors log the secret Slack URL** — `src/Jeebs.Services.Webhook/WebhookDriver.cs:91`
  `{@Request}` / `{@Response}` expand the `RequestUri`, which is the webhook secret. Fix: log only
  `(int)response.StatusCode` and the exception; `using` on request and response.
  Done. No test: there is no `Tests.Jeebs.Services.Webhook` project yet.
- [x] **B10 Email tag turns accents into `?`** — `src/Jeebs/Extensions/String/StringExtensions.ToASCII.cs`
  `Encoding.ASCII` replaces non-ASCII (`José` → `Jos?`). Fix: loop over chars, write `&#{(int)c};`.
  Done: renamed `ToHtmlEntities`, loops over runes (so emoji are one entity), tests updated.

## Phase 10 — PHP and WordPress data (B3, B8, B12) — issue #627

- [x] **B3 PHP strings cut at the first `;`** — `src/Jeebs/Functions/Php/PhpF.Deserialise.cs:88`
  `getString` ignores the stored length, so `Tom &amp; Jerry` in attachment metadata reads
  wrongly, shifts every later value, or throws from `PostAttachment.Info`. Fix: read length n and
  take n UTF-8 bytes (PHP counts bytes). Tests: a string with `;`, one with `é`; also correct the
  existing `s:15:"Deserialise_Tests"` case (it is 17 long).
  Done, plus tests for an emoji and for a `;` in an array not shifting the next value.
- [x] **B8 PHP numbers use the server culture** — `src/Jeebs/Functions/Php/PhpF.Deserialise.cs:37`
  `double.Parse` / `long.Parse` with no culture: on a German server `d:1.5;` reads as 15. Fix:
  pass `CultureInfo.InvariantCulture`. Done, with a `de-DE` test.
- [x] **B12 WordPress filters miss posts** — `src/Jeebs.WordPress/Query/PostsPartsBuilder.cs:227,290`
  Custom fields: `= 1` drops posts with two matching rows for one key; use `>= 1`. Taxonomies:
  a repeated term ID never matches `= Count`; use `.Distinct()` on the IDs.

## Phase 11 — log levels and small fixes (B7, B11) — issue #628

- [x] **B7 `IsEnabled` casts between mismatched enums** —
  `src/Jeebs.Logging.Serilog/SerilogLogger.cs:57`, `src/Jeebs/Logging/Log.cs:96`
  Wrap `LogLevel` is 1, 2, 4, 8, 16, 32; Serilog is 0–5. With minimum Information,
  `IsEnabled(Debug)` is true and `IsEnabled(Warning)` is always true; the Microsoft `LogLevel`
  overload is off the same way. Fix: use `LevelF.ConvertToSerilogLevel`, and a switch for the
  Microsoft levels. One test. Done (`Microsoft LogLevel.None` is never enabled); tests in
  `tests/Tests.Jeebs.Logging.Serilog/_/SerilogLogger/`.
- [x] **B11 `robots.txt` on one line** — `src/Jeebs.Mvc/Controllers/SimpleController.cs:32`
  Fix: `"User-agent: *\nAllow: /"`. Done.

Done in #632: `MvcController.Process` blocked on `.GetAwaiter().GetResult()` for failures; it is
removed, with a new `ProcessAsync(Result<T>, Func<T, IActionResult>)` to replace it.
Done in #628: the app name was added to every log message template (so every sink stored it, and
templates never grouped); it now goes into the console output template only.

---

# First audit — 2026-11-07 (v9.4.4)

## Phase 1 — one-line bugs — issue #602

- [x] **#3 PostgreSQL random sort** — `src/Jeebs.Data.Clients.PostgreSql/PostgreSqlDbClient.Queries.Custom.cs:107`
  change `RAND()` to `random()`. Fix the expected SQL in
  `tests/Tests.Jeebs.Data.Clients.PostgreSql/_/PostgreSqlDbClient/GetQuery_Tests.cs:344`.
- [x] **#5 Image save corrupts files** — `src/Jeebs.Services.Drivers.Drawing.Skia/ImageWrapper.cs:34`
  `File.OpenWrite(path)` → `File.Create(path)`.
- [x] **#4 Blank password locks user out**
  - `src/Jeebs.Auth.Data/AuthDataProvider.cs` `ChangeUserPasswordAsync`: fail first when
    `string.IsNullOrWhiteSpace(model.NewPassword)`.
  - `src/Jeebs.Auth.Data/AuthUserRepository.cs` `CreateAsync`: same check on `plainTextPassword`.
  - Tests: `tests/Tests.Jeebs.Auth.Data` (new project; still needs full coverage of Auth.Data).

## Phase 2 — string encryption round trip (#2) — issue #602

- [x] `src/Jeebs.Cryptography/Functions/CryptoF.Lock.cs` `CheckContents`: delete the
  `string str => str` branch so strings are JSON-serialised like everything else.
- No `Unlock` fallback: no app stores raw-string boxes from v9.0.0–v9.4.x.
- [x] Test: `tests/Tests.Jeebs.Cryptography/Extensions/StringExtensions/Decrypt_Tests4.cs`
  round-trips a string with byte and string keys. Existing fixture tests still pass.

## Phase 3 — transactions (#1) — issue #604

Behaviour change — part of the major version (see breaking changes above).

- [x] `src/Jeebs.Data.Common/UnitOfWork.cs`: dispose rolls back anything not committed;
  `Commit` / `CommitAsync` return `Result<bool>` (failure carries the exception);
  `CommitAsync<T>(T value)` returns `value` on success.
- [x] Writes commit on success with `.BindAsync(w.CommitAsync)`: `Db.ExecuteAsync.cs`,
  `Db.InsertAsync.cs`, `Repository.cs` (Create / Update / Delete).
- [x] `src/Jeebs.WordPress/WpDbQuery.cs` — reads only, no change needed.
- [x] Tests in `tests/Tests.Jeebs.Data.Common`: dispose rolls back / doesn't after commit;
  commit failure returns the exception; Db and Repository writes commit, skip commit on
  failure, and report commit failure.
- Note in the release: apps that call `StartWork` themselves must now call `Commit`.

**#12 won't do** (reads without a transaction): `IAdapter` takes an `IDbTransaction` and the
Dapper adapter gets its connection from `transaction.Connection`, so this needs adapter
methods that take an `IDbConnection` instead (14 files use `IAdapter`). Speed only, not
correctness: reads now roll back on dispose, which is harmless.

## Phase 4 — query builder merge + paging (#13, #11) — issue #606

- [x] **#13** Both `GetQuery` builders (predicates and `IQueryParts`) now live in
  `src/Jeebs.Data/DbClient.CustomQueries.cs`. Each client overrides only `RandomSort`,
  `GetLimitAndOffset` and (SQL Server, Rqlite) `QueryTerminator`. Net -344 lines.
  SQLite / Rqlite count queries now use `COUNT(*)` (same as SQLite's `COUNT()`).
- [x] **#11** `GetLimitAndOffset` writes the offset whenever `Skip > 0`, even with no
  `Maximum`. Test added to each client's `GetQuery_Tests.cs`, and to the new
  `tests/Tests.Jeebs.Data.Clients.Rqlite` project.
- [x] **Review fix:** `GetCountQuery` copied `Sort`, `Maximum` and `Skip` into the count, so a
  count with a skip returned no rows, and a sorted count failed on PostgreSQL / SQL Server.
  It now clears sort and paging. Count test added to every client.
- [x] **New:** SQL Server only allows `OFFSET … FETCH` after an `ORDER BY`, so paging with no
  sort failed there. `GetLimitAndOffset` now gets a `sorted` flag and SQL Server adds
  `ORDER BY (SELECT NULL)` when there's an offset and no sort.
- [x] **Leftover:** the five identical per-client `SortOrderExtensions.ToOperator` are replaced
  by one in `Jeebs.Data` (`src/Jeebs.Data/Extensions/SortOrder/`), used by the base builder.
  **Breaking:** callers must now import `Jeebs.Data` instead of `Jeebs.Data.Clients.*`.
- [x] **Flaky tests** (`MimeType` `Parse_Tests`, WordPress `Taxonomy` `AddCustomTaxonomy_Tests`):
  `MimeType`, `PostType` and `Taxonomy` shared an unlocked static `HashSet` that tests in parallel
  added to and read at once. `Enumerated` now has locked `Add` / `Snapshot` helpers used by all three.
  Also fixed: `Enumerated.Parse` cached failures, so a name parsed before it was registered as a
  custom type stayed unknown. Tests: concurrent add/parse, and register-after-failed-parse.
  Done on branch 618-add-sqlite-query-connection-logging.

## Phase 5 — concurrency and crash risks (#6, #7, #10) — issue #610

- [x] **#7** `ThreadF.FireAndForget` takes `Func<Task>` (runs with `Task.Run`, so it is never
  `async void`), plus an overload with an `onError` handler. Sign-in and the webhook driver pass
  handlers that log. The `Action` overload is removed (**breaking**). Tests in
  `tests/Tests.Jeebs/Functions/_/ThreadF/`.
- [x] `FireAndForget<T>(T state, Action<T> task)` deleted (nothing called it, and an async lambda
  passed to it would have been `async void`).
- [x] **#6** `Menu.LoadUri` returns its line (**breaking** delegate change); `LoadUrisAsync` uses
  `Parallel.ForAsync` (max 3) writing to an array slot per URI, so lines are kept in order.
  Timeouts (`TaskCanceledException` when the load itself wasn't cancelled) report "failed".
- [x] **#10** `RqliteDb.ExecuteAsync`: success = `RowsAffected > 0` only. Tests in
  `tests/Tests.Jeebs.Data.Clients.Rqlite/_/RqliteDb/`.
- [x] Confirmed against a real rqlite (2026-11-07): `apps/AppConsoleRq`'s "Updating deleted data"
  step got `"last_insert_id":5` with no rows affected, and `ExecuteAsync` returned `false`
  (the old check would have returned `true`). Note: DDL such as `CREATE TABLE` now reports
  `false` too, as it already did in the other clients.

## Phase 6 — auth hardening (#9, #8, #14) — issue #608, breaking

- [x] **#9** `HashPassword` uses `StrengthArgon.Interactive` (one shared `PasswordStrength`).
  `ValidateUserAsync` rehashes on sign-in when `PasswordNeedsRehash()` (wraps
  `ArgonPasswordNeedsRehash`), so no database column or migration is needed. A failed rehash
  update doesn't stop the sign-in.
- Rate limiting on the sign-in route: won't do.
- [x] **#14** Unknown emails verify against a dummy hash made with the current settings
  (created once on first use); disabled users verify their real hash before failing.
- [x] **#8** String keys use `ArgonHashBinary` (Interactive) with a 16-byte random salt.
  **Breaking, no version field:** boxes locked with a string key before this can't be opened.
  Byte-key boxes are unchanged. `Decrypt_Tests1` fixture regenerated.
- Tests: `ValidateUserAsync_Tests` (rehash, failed rehash, wrong password, disabled, not found),
  `PasswordNeedsRehash_Tests`, 16-byte salt check in `Locked` `Constructor_Tests`.

## Phase 7 — small cleanups — issue #612

- [x] **#15** `ImageWrapper.cs`: the image is decoded once into a `Lazy<SKImage>` field shared by
  `Width`, `Height`, `Save`, `ToByteArray` and `ApplyMask`, and disposed with the wrapper.
  No test project for the Skia driver; checked with a scratch program (load, size, mask,
  PNG bytes, save over a bigger file, dispose).
- [x] **#16** `JwtF.ValidateToken` catches `SecurityTokenExpiredException`; the existing
  expired-token test still passes.
- [x] **CS0618** MySqlConnector's global `MySqlConnectorLogManager.Provider` is obsolete and has
  no global replacement. `MySqlDbClient` now takes an `ILoggerFactory` and creates connections
  from a `MySqlDataSource` built with `UseLoggerFactory`, one per connection string (shared,
  because clients are transient). `Jeebs.Logging.Serilog.MySql` and the unused
  `MySqlConnector.Logging.Serilog` package are deleted. The build has no warnings now.
  Test: `GetConnection_Tests`. Confirmed against a real MySQL server (2026-11-07).

