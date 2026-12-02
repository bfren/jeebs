// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.WordPress.TypeHandlers.BooleanTypeHandler_Tests;

public class Parse_Tests
{
	[Theory]
	[InlineData(true)]
	[InlineData(1)]
	[InlineData(2L)]
	[InlineData((sbyte)1)]
	[InlineData("1")]
	[InlineData("y")]
	[InlineData("Y")]
	[InlineData("yes")]
	[InlineData("true")]
	[InlineData("True")]
	public void Valid_Value_Returns_True(object input)
	{
		// Arrange
		var handler = new BooleanTypeHandler();

		// Act
		var result = handler.Parse(input);

		// Assert
		Assert.True(result);
	}

	[Theory]
	[InlineData(null)]
	[InlineData(false)]
	[InlineData(0)]
	[InlineData(0L)]
	[InlineData("")]
	[InlineData("0")]
	[InlineData("2")]
	[InlineData("false")]
	[InlineData("n")]
	[InlineData("N")]
	[InlineData("no")]
	[InlineData("spam")]
	[InlineData("trash")]
	public void Invalid_Value_Returns_False(object? input)
	{
		// Arrange
		var handler = new BooleanTypeHandler();

		// Act
		var result = handler.Parse(input!);

		// Assert
		Assert.False(result);
	}

	[Fact]
	public void DBNull_Returns_False()
	{
		// Arrange
		var handler = new BooleanTypeHandler();

		// Act
		var result = handler.Parse(DBNull.Value);

		// Assert
		Assert.False(result);
	}
}
