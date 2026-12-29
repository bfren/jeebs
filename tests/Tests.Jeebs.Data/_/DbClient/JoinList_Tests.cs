// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Data.DbClient_Tests;

public class JoinList_Tests
{
	[Fact]
	public void Wrap_True_Returns_List_In_Parentheses()
	{
		// Arrange
		var client = Substitute.ForPartsOf<DbClient>();
		var (v0, v1) = (Rnd.Str, Rnd.Str);

		// Act
		var result = client.JoinList([v0, v1], true);

		// Assert
		Assert.Equal($"({v0}, {v1})", result);
	}

	[Fact]
	public void Wrap_False_Returns_List()
	{
		// Arrange
		var client = Substitute.ForPartsOf<DbClient>();
		var (v0, v1) = (Rnd.Str, Rnd.Str);

		// Act
		var result = client.JoinList([v0, v1], false);

		// Assert
		Assert.Equal($"{v0}, {v1}", result);
	}
}
