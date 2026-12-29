// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Reflection;
using Jeebs.Data.Attributes;

namespace Jeebs.Data.Functions.DataF_Tests;

public class GetModelProperties_Tests
{
	[Fact]
	public void Returns_Properties_Without_Ignored()
	{
		// Arrange

		// Act
		var result = DataF.GetModelProperties<TestModel>();

		// Assert
		Assert.Collection(result,
			x => Assert.Equal(nameof(TestModel.Foo), x.Name),
			x => Assert.Equal(nameof(TestModel.Bar), x.Name)
		);
	}

	[Fact]
	public void Returns_Array_So_Cache_Holds_Results()
	{
		// Arrange

		// Act
		var result = DataF.GetModelProperties<TestModel>();

		// Assert
		// A LINQ query would repeat the reflection each time it is read (#763)
		Assert.IsType<PropertyInfo[]>(result);
	}

	public sealed record class TestModel
	{
		public int Foo { get; set; }

		public string Bar { get; set; } = string.Empty;

		[Ignore]
		public bool Ignore { get; set; }
	}
}
