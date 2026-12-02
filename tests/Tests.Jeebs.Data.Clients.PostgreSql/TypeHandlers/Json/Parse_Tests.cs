// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Text.Json;
using Wrap.Exceptions;

namespace Jeebs.Data.Clients.PostgreSql.TypeHandlers.Json_Tests;

public class Parse_Tests
{
	[Theory]
	[InlineData("")]
	[InlineData(" ")]
	[InlineData("\n")]
	public void Null_Or_Whitespace_Throws_JsonException(string input)
	{
		// Arrange
		var handler = new JsonbTypeHandler<Test>();

		// Act
		var result = Record.Exception(() => handler.Parse(input));

		// Assert
		Assert.IsType<JsonException>(result);
	}

	[Fact]
	public void InvalidJson_Throws_JsonException()
	{
		// Arrange
		var handler = new JsonbTypeHandler<Test>();
		var input = Rnd.Str;

		// Act
		var result = Record.Exception(() => handler.Parse(input));

		// Assert
		var ex = Assert.IsType<UnsafeUnwrapException>(result);
		Assert.IsType<JsonException>(ex.InnerException);
	}

	[Fact]
	public void ValidJson_ReturnsObject()
	{
		// Arrange
		var handler = new JsonbTypeHandler<Test>();
		var v0 = Rnd.Str;
		var v1 = Rnd.Int;
		var input = $"{{\"foo\":\"{v0}\",\"bar\":{v1},\"ignore\":\"this\"}}";
		var expected = new Test { Foo = v0, Bar = v1 };

		// Act
		var result = handler.Parse(input);

		// Assert
		Assert.Equal(expected, result);
	}

	public record class Test
	{
		public string Foo { get; set; } = string.Empty;

		public int Bar { get; set; }

		public string? Empty { get; set; }
	}
}
