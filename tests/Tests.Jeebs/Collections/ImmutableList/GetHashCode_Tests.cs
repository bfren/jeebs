// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Collections.ImmutableList_Tests;

public class GetHashCode_Tests
{
	[Fact]
	public void Equal_Lists__HashSet_Keeps_One()
	{
		// Arrange
		var items = new[] { Rnd.Str, Rnd.Str, Rnd.Str };
		var l0 = new ImmutableList<string>(items);
		var l1 = new ImmutableList<string>(items);

		// Act
		var result = new HashSet<ImmutableList<string>> { l0, l1 };

		// Assert
		Assert.Single(result);
	}

	[Fact]
	public void Different_Order__Returns_Different_HashCode()
	{
		// Arrange
		var i0 = Rnd.Str;
		var i1 = Rnd.Str;
		var l0 = new ImmutableList<string>([i0, i1]);
		var l1 = new ImmutableList<string>([i1, i0]);

		// Act
		var r0 = l0.GetHashCode();
		var r1 = l1.GetHashCode();

		// Assert
		Assert.NotEqual(r0, r1);
	}

	[Fact]
	public void Null_Item__Equal_Lists_Return_Same_HashCode()
	{
		// Arrange
		var item = Rnd.Str;
		var l0 = new ImmutableList<string?>([item, null]);
		var l1 = new ImmutableList<string?>([item, null]);

		// Act
		var r0 = l0.GetHashCode();
		var r1 = l1.GetHashCode();

		// Assert
		Assert.Equal(r0, r1);
	}
}
