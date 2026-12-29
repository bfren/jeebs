// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.Web.Auth.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace Jeebs.Auth.Jwt;

public static partial class JwtConfigExtensions
{
	/// <summary>
	/// Return the settings a token must match to be valid: its signing key, issuer, audience and expiry time.
	/// </summary>
	/// <param name="this">JwtConfig.</param>
	/// <returns>
	/// Token validation parameters, with a decryption key if <see cref="JwtConfig.EncryptingKey"/> is set.
	/// </returns>
	public static TokenValidationParameters GetTokenValidationParameters(this JwtConfig @this)
	{
		var parameters = new TokenValidationParameters
		{
			RequireExpirationTime = true,
			ValidIssuer = @this.Issuer,
			ValidAudience = @this.Audience ?? @this.Issuer,
			IssuerSigningKey = @this.GetSigningKey()
		};

		if (@this.GetEncryptingKey() is Some<SecurityKey>(var k))
		{
			parameters.TokenDecryptionKey = k;
		}

		return parameters;
	}
}
