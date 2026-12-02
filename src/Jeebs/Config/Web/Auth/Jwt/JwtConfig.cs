// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Microsoft.Extensions.Options;

namespace Jeebs.Config.Web.Auth.Jwt;

/// <summary>
/// JSON Web Tokens (JWT) configuration.
/// </summary>
public sealed record class JwtConfig : IOptions<JwtConfig>
{
	/// <summary>
	/// Path to this configuration section.
	/// </summary>
	public static readonly string Key = AuthConfig.Key + ":jwt";

	/// <summary>
	/// Key used to sign tokens (at least JwtSecurity.SigningKeyBytes long).
	/// </summary>
	public string SigningKey { get; init; } = string.Empty;

	/// <summary>
	/// [Optional] Key used to encrypt tokens - if not set, tokens are not encrypted.
	/// </summary>
	public string? EncryptingKey { get; init; }

	/// <summary>
	/// URL of application issuing this token.
	/// </summary>
	public string Issuer { get; init; } = string.Empty;

	/// <summary>
	/// URL of application using this token.
	/// </summary>
	public string Audience { get; init; } = string.Empty;

	/// <summary>
	/// Number of hours the token will be valid for.
	/// </summary>
	public int ValidForHours { get; init; } = 1;

	/// <summary>
	/// Whether or not the configuration is valid.
	/// </summary>
	public bool IsValid =>
		!string.IsNullOrEmpty(SigningKey)
		&& !string.IsNullOrEmpty(Issuer)
		&& !string.IsNullOrEmpty(Audience);

	/// <inheritdoc/>
	JwtConfig IOptions<JwtConfig>.Value =>
		this;
}
