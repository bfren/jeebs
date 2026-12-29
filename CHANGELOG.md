# Changelog

All notable changes to Jeebs v9 are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

For 9.4.6 and earlier, see the [GitHub releases](https://github.com/bfren/jeebs/releases).

## [Unreleased]

### Fixed

- `DateTimeInt` accepts the 29th, 30th and 31st of a month, where it treated them as invalid and wrote them as `000000000000`. Values already saved as zeros can't be recovered (#779).
- `DateTimeInt` values that are all zeros, the wrong length or before the year 1000 can be read from JSON, where they stopped the whole object from loading. Zeros and values of the wrong length are read as `DateTimeInt.MinValue` (#779).

## [9.4.7] - 2026-12-29

### Changed

- Updated the Microsoft.Extensions packages, and the related Microsoft and System packages, to 11.0.1, from 10.0.16. Jeebs still targets .NET 10, so `Microsoft.AspNetCore.Authentication.JwtBearer` stays on 10.0.16, as later versions need .NET 11 (#769).
- Updated to [MySqlConnector 3.1.0](https://github.com/mysql-net/MySqlConnector/releases/tag/3.1.0), from 2.6.2, which has three security fixes. With `SslMode=VerifyCA` or `VerifyFull` an untrusted server certificate now fails, and a `TransactionScope` with no isolation level now uses `SERIALIZABLE` (#769).
- Updated to [Npgsql 11.0.0](https://www.npgsql.org/doc/release-notes/11.0.html), from 10.0.4. Remove `Multiplexing` and `Write Coalescing Buffer Threshold Bytes` from your connection strings, as they are no longer supported (#769).
- Updated to [Microsoft.Data.SqlClient 8.0.0](https://github.com/dotnet/SqlClient/releases/tag/v8.0.0), from 7.1.2. Waiting for a pooled connection now counts towards `Connect Timeout`, so a busy app may time out sooner (#769).
- Updated to [System.IdentityModel.Tokens.Jwt 8.26.0](https://www.nuget.org/packages/System.IdentityModel.Tokens.Jwt/8.26.0) and the matching Microsoft.IdentityModel packages, from 8.25.0 (#769).
- Updated to [Serilog.Extensions.Hosting 11.0.1](https://www.nuget.org/packages/Serilog.Extensions.Hosting/11.0.1), from 10.0.0, and [Serilog.Sinks.File 8.0.0](https://www.nuget.org/packages/Serilog.Sinks.File/8.0.0), from 7.0.0 (#769).
- Updated to [Wrap 1.4.3](https://github.com/bfren/wrap/releases/tag/v1.4.3) (with Wrap.Id.Dapper), from 1.4.2, and [Rnd 11.0.3](https://github.com/bfren/rnd/releases/tag/v11.0.3), from 11.0.2 (#769).

[Unreleased]: https://github.com/bfren/jeebs/compare/v9.4.7...HEAD
[9.4.7]: https://github.com/bfren/jeebs/compare/v9.4.6...v9.4.7
