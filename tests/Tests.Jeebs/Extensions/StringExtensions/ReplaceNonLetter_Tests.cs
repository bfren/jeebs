// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.StringExtensions_Tests;

public class ReplaceNonLetter_Tests
{
	[Theory]
	[InlineData("")]
	public void NullOrEmpty_ReturnsOriginal(string input)
	{
		// Arrange

		// Act
		var r0 = input.ReplaceNonLetter();
		var r1 = input.ReplaceNonLetter(Rnd.Str);

		// Assert
		Assert.Equal(input, r0);
		Assert.Equal(input, r1);
	}

	[Theory]
	[InlineData(" {B)e(n_ G}re $%en&", "BenGreen")]
	[InlineData("Ben_Green_2", "BenGreen")]
	[InlineData("B3n 9r33n", "Bnrn")]
	public void String_ReturnsValueWithNonLetterCharactersRemoved(string input, string expected)
	{
		// Arrange

		// Act
		var result = input.ReplaceNonLetter();

		// Assert
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData("Ben_Green_2", null, "BenGreen")]
	[InlineData("B3nGr33n", "e", "BenGren")]
	[InlineData("Ben_Green_2", "-", "Ben-Green-")]
	public void String_ReturnsValueWithNonLetterCharactersReplaced(string input, string? with, string expected)
	{
		// Arrange

		// Act
		var result = input.ReplaceNonLetter(with!);

		// Assert
		Assert.Equal(expected, result);
	}
}
