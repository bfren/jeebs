// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Query;

namespace Jeebs.Data.Functions.DataF_Tests;

public class GetDriverParameters_Tests
{
	[Fact]
	public void Null__Returns_Empty_Object()
	{
		// Arrange

		// Act
		var result = DataF.GetDriverParameters(null);

		// Assert
		Assert.Equal(typeof(object), result.GetType());
	}

	[Fact]
	public void Other_Object__Returns_Same_Object()
	{
		// Arrange
		var param = new { Id = Rnd.Int };

		// Act
		var result = DataF.GetDriverParameters(param);

		// Assert
		Assert.Same(param, result);
	}

	[Fact]
	public void Dictionary__Returns_Plain_Values_With_Null_For_None()
	{
		// Arrange
		var name = Rnd.Str;
		var id = Rnd.Int;
		var param = new QueryParametersDictionary { { "Name", name }, { "@Id", id }, { "Missing", M.None } };

		// Act
		var result = DataF.GetDriverParameters(param);

		// Assert - DapperAdapter.CanCache only checks the values of this type (#755)
		var dictionary = Assert.IsType<IEnumerable<KeyValuePair<string, object?>>>(result, exactMatch: false);
		Assert.Collection(dictionary,
			x => { Assert.Equal("Name", x.Key); Assert.Equal(name, x.Value); },
			x => { Assert.Equal("@Id", x.Key); Assert.Equal(id, x.Value); },
			x => { Assert.Equal("Missing", x.Key); Assert.Null(x.Value); }
		);
	}

	[Fact]
	public void List_Of_Dictionaries__Returns_Plain_Values_For_Each()
	{
		// Arrange
		var name = Rnd.Str;
		var param = new[]
		{
			new QueryParametersDictionary { { "Name", name } },
			new QueryParametersDictionary { { "Name", M.None } }
		};

		// Act
		var result = DataF.GetDriverParameters(param);

		// Assert
		var list = Assert.IsType<IEnumerable<object>>(result, exactMatch: false);
		Assert.Collection(list,
			x => Assert.Equal(name, Assert.IsType<Dictionary<string, object?>>(x)["Name"]),
			x => Assert.Null(Assert.IsType<Dictionary<string, object?>>(x)["Name"])
		);
	}
}
