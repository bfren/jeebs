// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.DateTimeExtensions_Tests;

public class ToSortableString_Tests
{
	[Fact]
	public void Date_Returns_Sortable_Formatted_String()
	{
		// Arrange
		var date = Rnd.DateTime;
		var expected = date.ToString("yyyy-MM-dd HH:mm:ss.ffff");

		// Act
		var result = date.ToSortableString();

		// Assert
		Assert.Equal(expected, result);
	}

	// The date is in summer, so on a computer set to UK time this fails if the server's offset is used - #773
	[Theory]
	[InlineData(DateTimeKind.Unspecified)]
	[InlineData(DateTimeKind.Utc)]
	public void Not_Local__Is_Not_Converted(DateTimeKind kind)
	{
		// Arrange
		var date = new DateTime(2026, 6, 1, 0, 30, 0, kind);

		// Act
		var result = date.ToSortableString();

		// Assert
		Assert.Equal("2026-06-01 00:30:00.0000", result);
	}

	[Fact]
	public void Local__Is_Converted_To_Utc()
	{
		// Arrange
		var date = new DateTime(2026, 6, 1, 0, 30, 0, DateTimeKind.Utc).ToLocalTime();

		// Act
		var result = date.ToSortableString();

		// Assert
		Assert.Equal("2026-06-01 00:30:00.0000", result);
	}
}
