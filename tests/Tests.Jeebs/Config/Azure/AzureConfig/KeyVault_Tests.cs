// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Microsoft.Extensions.Configuration;

namespace Jeebs.Config.Azure.AzureConfig_Tests;

public class KeyVault_Tests
{
	[Fact]
	public void Binds_From_KeyVault_Section()
	{
		// Arrange
		var name = Rnd.Str;
		var tenantId = Rnd.Str;
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				[$"{KeyVault.KeyVaultConfig.Key}:name"] = name,
				[$"{KeyVault.KeyVaultConfig.Key}:tenantId"] = tenantId
			})
			.Build();

		// Act
		var result = config.GetSection(AzureConfig.Key).Get<AzureConfig>();

		// Assert
		Assert.NotNull(result);
		Assert.Equal(name, result.KeyVault.Name);
		Assert.Equal(tenantId, result.KeyVault.TenantId);
	}
}
