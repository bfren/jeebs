// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data;

namespace Jeebs.WordPress.TypeHandlers.BooleanTypeHandler_Tests;

public class SetValue_Tests
{
	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void Sets_Value(bool input)
	{
		// Arrange
		var handler = new BooleanTypeHandler();
		var parameter = Substitute.For<IDbDataParameter>();

		// Act
		handler.SetValue(parameter, input);

		// Assert
		parameter.Received().Value = input;
	}
}
