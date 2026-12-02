// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Globalization;

namespace Jeebs.Functions.PhpF_Tests;

public class Deserialise_Tests
{
	public static readonly string SerialisedArray = @"a:2:{i:1;a:2:{i:1;s:6:""Orange"";i:0;s:5:""Apple"";}i:0;s:12:""Sample Array"";}";

	[Theory]
	[InlineData("b:1;", true)]
	[InlineData("b:0;", false)]
	[InlineData("i:-9223372036854775808;", long.MinValue)]
	[InlineData("i:9223372036854775807;", long.MaxValue)]
	[InlineData("d:-1.7976931348623157E+308;", double.MinValue)]
	[InlineData("d:1.7976931348623157E+308;", double.MaxValue)]
	[InlineData("s:0:\"\";", "")]
	[InlineData("s:17:\"Deserialise_Tests\";", nameof(Deserialise_Tests))]
	[InlineData("s:15:\"Tom &amp; Jerry\";", "Tom &amp; Jerry")]
	[InlineData("s:6:\"José;\";", "José;")]
	[InlineData("s:6:\"a😀b\";", "a😀b")]
	[InlineData("N;", "")]
	public void String_Returns_Deserialised_Value<T>(string input, T expected)
		where T : notnull
	{
		// Arrange

		// Act
		var result = PhpF.Deserialise(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void String_Returns_Deserialised_Array()
	{
		// Arrange

		// Act
		var result = PhpF.Deserialise(SerialisedArray);

		// Assert
		var outer = Assert.IsType<PhpF.AssociativeArray>(result);
		Assert.Equal("Sample Array", outer[0]);
		var inner = Assert.IsType<PhpF.AssociativeArray>(outer[1]);
		Assert.Equal("Apple", inner[0]);
		Assert.Equal("Orange", inner[1]);
	}

	[Fact]
	public void Number__Ignores_Current_Culture()
	{
		// Arrange
		var culture = CultureInfo.CurrentCulture;
		CultureInfo.CurrentCulture = new("de-DE");

		try
		{
			// Act
			var d = PhpF.Deserialise("d:1.5;");
			var i = PhpF.Deserialise("i:-1000;");

			// Assert
			Assert.Equal(1.5d, d);
			Assert.Equal(-1000L, i);
		}
		finally
		{
			CultureInfo.CurrentCulture = culture;
		}
	}

	[Fact]
	public void String_With_Semicolon_In_Array__Does_Not_Shift_Later_Values()
	{
		// Arrange
		var input = "a:2:{s:4:\"name\";s:15:\"Tom &amp; Jerry\";s:5:\"width\";i:640;}";

		// Act
		var result = PhpF.Deserialise(input);

		// Assert
		var array = Assert.IsType<PhpF.AssociativeArray>(result);
		Assert.Equal("Tom &amp; Jerry", array["name"]);
		Assert.Equal(640L, array["width"]);
	}
}
