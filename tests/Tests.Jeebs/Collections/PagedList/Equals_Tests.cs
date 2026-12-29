// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Collections.PagedList_Tests;

public class Equals_Tests
{
	[Fact]
	public void Plain_List_With_Same_Items__Returns_False_Both_Ways()
	{
		// Arrange
		var items = new[] { Rnd.Str, Rnd.Str, Rnd.Str };
		var plain = new ImmutableList<string>(items);
		var paged = new PagedList<string>(new PagingValues(), items);

		// Act
		var r0 = plain == paged;
		var r1 = paged == plain;

		// Assert
		Assert.False(r0);
		Assert.False(r1);
	}

	[Fact]
	public void Same_Values_And_Items__Returns_True()
	{
		// Arrange
		var items = new[] { Rnd.Str, Rnd.Str, Rnd.Str };
		var l0 = new PagedList<string>(new PagingValues(), items);
		var l1 = new PagedList<string>(new PagingValues(), items);

		// Act
		var result = l0 == l1;

		// Assert
		Assert.True(result);
	}
}
