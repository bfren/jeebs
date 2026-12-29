// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Mvc.Enums;
using Jeebs.Mvc.Models;

namespace Jeebs.Mvc.Op_Tests;

public class Message_Tests
{
	[Fact]
	public void Message_Set__Returns_Message()
	{
		// Arrange
		var message = Alert.Info(Rnd.Str);
		var jsonResult = (Op<int>)Op.Create(Rnd.Int, message);

		// Act
		var result = jsonResult.Message;

		// Assert
		Assert.Same(message, result);
	}

	[Fact]
	public void Result_Is_Ok__Returns_Success()
	{
		// Arrange
		var jsonResult = new Op<Guid>(Rnd.Guid);

		// Act
		var result = jsonResult.Message;

		// Assert
		Assert.Equal(AlertType.Success, result.Type);
		Assert.Equal(nameof(AlertType.Success), result.Text);
	}

	[Fact]
	public void Result_Is_Failure__Returns_Error()
	{
		// Arrange
		var failure = R.Fail(Rnd.Str);
		var fail = R.Fail(failure);
		var jsonResult = new Op<long>(fail);

		// Act
		var result = jsonResult.Message;

		// Assert
		Assert.Equal(AlertType.Error, result.Type);
		Assert.Equal(failure.Message, result.Text);
	}

	[Fact]
	public void Result_Is_Failure__With_Exception__Hides_Failure_Text()
	{
		// Arrange
		// the text of a failed query names tables and columns, which visitors must not see (#761)
		var query = Rnd.Str;
		var failure = R.Fail(new InvalidOperationException(Rnd.Str))
			.WithMessage("Error executing query '{Query}'.")
			.WithArgs(query);
		var jsonResult = new Op<long>(failure);

		// Act
		var result = jsonResult.Message;

		// Assert
		Assert.Equal(AlertType.Error, result.Type);
		Assert.Equal("Sorry, something went wrong.", result.Text);
	}

	[Fact]
	public void Result_Is_Failure__With_Exception__Message_Set__Returns_Message()
	{
		// Arrange
		var message = Alert.Error(Rnd.Str);
		var jsonResult = new Op<long>(R.Fail(new InvalidOperationException(Rnd.Str))) { Message = message };

		// Act
		var result = jsonResult.Message;

		// Assert
		Assert.Same(message, result);
	}
}
