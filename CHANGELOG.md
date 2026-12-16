# Changelog

All notable changes to Jeebs are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

For 10.0.0-beta.9 and earlier, see the [GitHub releases](https://github.com/bfren/jeebs/releases).

## [Unreleased]

## [10.0.0-beta.10] - 2026-12-16

### Changed

- **Breaking:** updated to [Wrap 3.0.0-rc.2](https://github.com/bfren/wrap/releases/tag/v3.0.0-rc.2) (with Wrap.Id.Dapper, Wrap.Mvc and Wrap.Testing), from 3.0.0-beta.2. If your own code uses Wrap directly, it needs the same changes as Jeebs did: `F.DefaultCulture` is now `F.DisplayCulture`, the parse functions for each type are now `M.Parse<T>` (so `M.ParseInt32(s)` is `M.Parse<int>(s)`), and `Iterate` is replaced by `foreach` (#713).
- **Breaking:** `JsonF` reads a `DateTime` with the invariant culture, not Wrap's default culture, so a date written with slashes is read month first: `"01/02/2026"` is now 2 January, not 1 February, and `"13/02/2026"` can't be read, so it gives `DateTime.MinValue`. ISO 8601 dates, such as `"2026-02-01T10:00:00Z"`, are read as before (#713).

### Fixed

- Disabling or deleting a user now ends their cookie sessions. `WithCookie()` reads the user on each signed-in request, and signs them out if they are disabled or can't be read, which includes a failed database query. Before, the cookie was trusted until it expired. Nothing is checked if the cookie has no user ID, or no `IAuthDataProvider` is registered (#688).
- `ChangeUserPasswordAsync` fails for a disabled user, as `ValidateUserAsync` does. Before, a disabled user who was still signed in could change their password (#688).

[Unreleased]: https://github.com/bfren/jeebs/compare/v10.0.0-beta.10...HEAD
[10.0.0-beta.10]: https://github.com/bfren/jeebs/compare/v10.0.0-beta.9...v10.0.0-beta.10
