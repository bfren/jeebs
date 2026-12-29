// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Functions;

namespace Jeebs.Internals.JsonConverters.DateTimeJsonConverter_Tests;

public class WriteJson_Tests : Setup
{
	// The date is in summer, so on a computer set to UK time this fails if the server's offset is used - #757
	[Theory]
	[InlineData(DateTimeKind.Unspecified)]
	[InlineData(DateTimeKind.Utc)]
	public void Not_Local__Is_Not_Converted(DateTimeKind kind)
	{
		// Arrange
		var opt = GetOptions();
		var input = new DateTime(2026, 6, 1, 0, 30, 0, kind);

		// Act
		var result = JsonF.Serialise(input, opt);

		// Assert
		Assert.Equal("\"2026-06-01T00:30:00\"", result);
	}

	[Fact]
	public void Local__Is_Converted_To_Utc()
	{
		// Arrange
		var opt = GetOptions();
		var input = new DateTime(2026, 6, 1, 0, 30, 0, DateTimeKind.Utc).ToLocalTime();

		// Act
		var result = JsonF.Serialise(input, opt);

		// Assert
		Assert.Equal("\"2026-06-01T00:30:00\"", result);
	}
}
