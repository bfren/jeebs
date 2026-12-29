# Jeebs.Auth.Jwt

Creates and checks JSON Web Tokens (JWTs), which prove who a user is without looking them up each time.

## Install

```bash
dotnet add package Jeebs.Auth.Jwt --prerelease
```

To protect controllers in an MVC app with tokens, use [Jeebs.Mvc.Auth](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc.Auth), which includes this package.

## Usage

```csharp
using System.Security.Claims;
using Jeebs.Auth.Jwt.Functions;
using Jeebs.Config.Web.Auth.Jwt;
using Wrap;
using Wrap.Extensions;
using Wrap.Linq;

var config = new JwtConfig
{
	SigningKey = JwtF.GenerateSigningKey(), // in a real app, generate this once and keep it secret
	Issuer = "https://example.com",
	Audience = "https://example.com",
	ValidForHours = 1
};

var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "Ben")], "SignIn"));

var name =
	from token in JwtF.CreateToken(config, user)
	from principal in JwtF.ValidateToken(config, token)
	select principal.Identity?.Name ?? "Unknown";

Console.WriteLine(name.UnwrapOr("Invalid token")); // Ben
```

The user must be authenticated, which is why the `ClaimsIdentity` is given an authentication type (`SignIn`).

With dependency injection, use `IAuthJwtProvider`, which has the same two methods and reads its settings from `jeebs:web:auth:jwt`.

## Good to know

- The signing key must be at least 32 characters long. `JwtF.GenerateSigningKey()` creates one.
- Tokens are signed, so they can't be changed, but anyone who has one can read it. To encrypt them as well, set `EncryptingKey` to at least 64 characters, from `JwtF.GenerateEncryptingKey()`.
- A token works until it expires, even if the user is disabled, so keep `ValidForHours` low.
- An expired or invalid token is a failure, not an exception.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Auth.Jwt)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
