// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Data.DbClient_Tests;

public class GetParamRef_Tests
{
	[Fact]
	public void Returns_Name_With_At_Prefix()
	{
		// Arrange
		var client = Substitute.ForPartsOf<DbClient>();
		var name = Rnd.Str;

		// Act
		var result = client.GetParamRef(name);

		// Assert
		Assert.Equal($"@{name}", result);
	}
}
