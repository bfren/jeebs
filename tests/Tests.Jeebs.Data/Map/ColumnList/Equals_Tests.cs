// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;

namespace Jeebs.Data.Map.ColumnList_Tests;

public class Equals_Tests
{
	[Fact]
	public void Plain_List_With_Same_Items__Returns_False_Both_Ways()
	{
		// Arrange
		var items = new[] { Substitute.For<IColumn>(), Substitute.For<IColumn>() };
		var plain = new ImmutableList<IColumn>(items);
		var columns = new ColumnList(items);

		// Act
		var r0 = plain == columns;
		var r1 = columns == plain;

		// Assert
		Assert.False(r0);
		Assert.False(r1);
	}

	[Fact]
	public void Same_Items__Returns_True()
	{
		// Arrange
		var items = new[] { Substitute.For<IColumn>(), Substitute.For<IColumn>() };
		var l0 = new ColumnList(items);
		var l1 = new ColumnList(items);

		// Act
		var result = l0 == l1;

		// Assert
		Assert.True(result);
	}
}
