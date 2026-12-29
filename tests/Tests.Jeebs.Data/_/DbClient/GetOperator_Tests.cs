// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Enums;

namespace Jeebs.Data.DbClient_Tests;

public class GetOperator_Tests
{
	[Fact]
	public void Returns_Sql_Operator()
	{
		// Arrange
		var client = Substitute.ForPartsOf<DbClient>();

		// Act
		var result = client.GetOperator(Compare.NotIn);

		// Assert
		Assert.Equal("NOT IN", result);
	}
}
