// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.StringExtensions_Tests;

public class TrimStart_Tests
{
	[Theory]
	[InlineData("Ben Green", "Ben ", "Green")]
	[InlineData("BenBen", "Ben", "Ben")]
	[InlineData("Ben", "Ben", "")]
	public void StartsWithValue_ReturnsValueWithStartRemoved(string input, string value, string expected)
	{
		// Arrange

		// Act
		var result = StringExtensions.TrimStart(input, value);

		// Assert
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData("Ben Green", "Green")]
	[InlineData("Ben", "ben")]
	[InlineData("", "Ben")]
	public void DoesNotStartWithValue_ReturnsOriginal(string input, string value)
	{
		// Arrange

		// Act
		var result = StringExtensions.TrimStart(input, value);

		// Assert
		Assert.Equal(input, result);
	}
}
