// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Functions.JsonF_Tests;

public class CopyOptions_Tests
{
	[Fact]
	public void Copies_All_Settings()
	{
		// Arrange - MaxDepth is safe to raise while other tests are using the options
		var original = JsonF.CopyOptions();
		var custom = JsonF.CopyOptions();
		custom.MaxDepth = 100;

		try
		{
			JsonF.Options = custom;

			// Act
			var result = JsonF.CopyOptions();

			// Assert
			Assert.NotSame(custom, result);
			Assert.Equal(custom.MaxDepth, result.MaxDepth);
			Assert.Equal(custom.PropertyNamingPolicy, result.PropertyNamingPolicy);
			Assert.Equal(custom.Converters, result.Converters);
		}
		finally
		{
			JsonF.Options = original;
		}
	}
}
