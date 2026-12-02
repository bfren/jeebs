// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Mvc.Enums;

namespace Jeebs.Mvc.Auth.AuthResult_Tests;

public class TryAgain_Tests
{
	[Fact]
	public void Creates_With_Correct_Values()
	{
		// Arrange

		// Act
		var result = new AuthOp.TryAgain();

		// Assert
		Assert.False(result.Success);
		Assert.Equal(AlertType.Error, result.Message.Type);
		Assert.Equal("Try again.", result.Message.Text);
		Assert.Equal(401, result.StatusCode);
		Assert.Null(result.Value);
	}
}
