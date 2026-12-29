// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Text;
using Jeebs.Config.Web.Auth.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace Jeebs.Auth.Jwt.JwtConfigExtensions_Tests;

public class GetTokenValidationParameters_Tests
{
	private static JwtConfig GetConfig(string? encryptingKey) =>
		new()
		{
			SigningKey = Rnd.StringF.Get(32),
			EncryptingKey = encryptingKey,
			Issuer = Rnd.Str,
			Audience = Rnd.Str
		};

	private static string GetKey(SecurityKey key) =>
		Encoding.UTF8.GetString(Assert.IsType<SymmetricSecurityKey>(key).Key);

	[Fact]
	public void Without_Encrypting_Key__Uses_Config__Has_No_Decryption_Key()
	{
		// Arrange
		var config = GetConfig(null);

		// Act
		var result = config.GetTokenValidationParameters();

		// Assert
		Assert.True(result.RequireExpirationTime);
		Assert.Equal(config.Issuer, result.ValidIssuer);
		Assert.Equal(config.Audience, result.ValidAudience);
		Assert.Equal(config.SigningKey, GetKey(result.IssuerSigningKey));
		Assert.Null(result.TokenDecryptionKey);
	}

	[Fact]
	public void With_Encrypting_Key__Has_Decryption_Key()
	{
		// Arrange
		var encryptingKey = Rnd.StringF.Get(64);

		// Act
		var result = GetConfig(encryptingKey).GetTokenValidationParameters();

		// Assert
		Assert.Equal(encryptingKey, GetKey(result.TokenDecryptionKey));
	}
}
