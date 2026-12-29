// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Functions;

namespace Jeebs.Internals.JsonConverters.DateTimeJsonConverter_Tests;

public class ReadJson_Tests : Setup
{
	// The dates are in summer, so on a computer set to UK time these fail if the server's offset is used - #757
	[Theory]
	[InlineData("2026-06-01T10:00:00", 10)]
	[InlineData("2026-06-01T10:00:00Z", 10)]
	[InlineData("2026-06-01T10:00:00+02:00", 8)]
	[InlineData("2026-06-01T10:00:00-05:00", 15)]
	public void Valid_Input__Returns_Utc_Value(string input, int expectedHour)
	{
		// Arrange
		var opt = GetOptions();
		var expected = new DateTime(2026, 6, 1, expectedHour, 0, 0);

		// Act
		var result = JsonF.Deserialise<DateTime>($"\"{input}\"", opt);

		// Assert
		var ok = result.AssertOk();
		Assert.Equal(expected, ok);
		Assert.Equal(DateTimeKind.Utc, ok.Kind);
	}

	[Theory]
	[InlineData("")]
	[InlineData(" ")]
	[InlineData("invalid")]
	public void Invalid_Input__Returns_Utc_MinValue(string input)
	{
		// Arrange
		var opt = GetOptions();

		// Act
		var result = JsonF.Deserialise<DateTime>($"\"{input}\"", opt);

		// Assert
		var ok = result.AssertOk();
		Assert.Equal(DateTime.MinValue, ok);
		Assert.Equal(DateTimeKind.Utc, ok.Kind);
	}
}
