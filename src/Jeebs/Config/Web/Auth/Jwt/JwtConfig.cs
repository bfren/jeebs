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
	/// Gets the key used to sign tokens (at least JwtSecurity.SigningKeyBytes long).
	/// </summary>
	public string SigningKey { get; init; } = string.Empty;

	/// <summary>
	/// Gets the optional key used to encrypt tokens - if not set, tokens are not encrypted.
	/// </summary>
	public string? EncryptingKey { get; init; }

	/// <summary>
	/// Gets the URL of application issuing this token.
	/// </summary>
	public string Issuer { get; init; } = string.Empty;

	/// <summary>
	/// Gets the URL of application using this token.
	/// </summary>
	public string Audience { get; init; } = string.Empty;

	/// <summary>
	/// Gets the number of hours the token will be valid for.
	/// </summary>
	public int ValidForHours { get; init; } = 1;

	/// <summary>
	/// Gets whether the signing key, issuer and audience are set, and the encrypting key is not empty
	/// (<see langword="null"/> is valid, as it is optional).
	/// </summary>
	public bool IsValid =>
		!string.IsNullOrEmpty(SigningKey)
		&& !string.IsNullOrEmpty(Issuer)
		&& !string.IsNullOrEmpty(Audience)
		&& EncryptingKey is not "";

	/// <inheritdoc/>
	JwtConfig IOptions<JwtConfig>.Value =>
		this;
}
