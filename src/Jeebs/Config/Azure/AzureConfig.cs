// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Microsoft.Extensions.Options;

namespace Jeebs.Config.Azure;

/// <summary>
/// Azure Configuration.
/// </summary>
public sealed record class AzureConfig : IOptions<AzureConfig>
{
	/// <summary>
	/// Path to this configuration section.
	/// </summary>
	public static readonly string Key = JeebsConfig.Key + ":azure";

	/// <summary>
	/// Azure Key Vault configuration.
	/// </summary>
	public KeyVault.KeyVaultConfig KeyVault { get; init; } = new();

	/// <inheritdoc/>
	AzureConfig IOptions<AzureConfig>.Value =>
		this;
}
