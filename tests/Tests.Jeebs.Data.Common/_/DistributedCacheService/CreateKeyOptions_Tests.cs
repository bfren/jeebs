// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jeebs.Data.Common.DistributedCacheService_Tests;

public class CreateKeyOptions_Tests
{
	[Fact]
	public void App_Options_Leave_Out_Values__Writes_Every_Value()
	{
		// Arrange - values left out of the JSON would be missing from the key, and wrong when read from the cache
		var app = new JsonSerializerOptions
		{
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
			IgnoreReadOnlyFields = true,
			IgnoreReadOnlyProperties = true
		};

		// Act
		var result = DistributedCacheService.CreateKeyOptions(app);

		// Assert
		Assert.Equal("""{"ReadOnly":0}""", JsonSerializer.Serialize(new Model(), result));
		Assert.False(result.IgnoreReadOnlyFields);
	}

	public sealed class Model
	{
		public int ReadOnly { get; }
	}
}
