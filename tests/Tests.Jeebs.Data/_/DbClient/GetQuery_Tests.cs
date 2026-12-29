// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Enums;
using Jeebs.Data.Map;
using Jeebs.Data.Query;
using Jeebs.Functions;

namespace Jeebs.Data.DbClient_Tests;

public class GetQuery_Tests : DbClient_Setup
{
	private const string RepeatedMessage =
		"More than one filter uses a parameter called '{Name}': give each one a different name, " +
		"and don't use P0, P1 and so on, which are used by the other filters.";

	private static QueryParts GetParts(params (string clause, IQueryParametersDictionary parameters)[] custom) =>
		new(new TestTable()) { WhereCustom = ListF.Create(custom) };

	// 'Value' and '@Value' are one parameter to Dapper, and 'Value' and 'value' are one to every driver but SQLite's
	[Theory]
	[InlineData("Value")]
	[InlineData("value")]
	[InlineData("@Value")]
	[InlineData(":Value")]
	[InlineData("?Value")]
	public void Custom_Filters_Share_Parameter_Name__Returns_Failure(string name)
	{
		// Arrange
		var (client, _) = Setup();
		var parts = GetParts(
			(Rnd.Str, new QueryParametersDictionary { { "Value", Rnd.Str } }),
			(Rnd.Str, new QueryParametersDictionary { { name, Rnd.Str } })
		);

		// Act
		var r0 = client.GetQuery(parts);
		var r1 = client.GetCountQuery(parts);

		// Assert
		r0.AssertFailure(RepeatedMessage, name);
		r1.AssertFailure(RepeatedMessage, name);
	}

	[Fact]
	public void Custom_Filters_Share_Parameter_Name_And_Value__Returns_Failure()
	{
		// Arrange
		var (client, _) = Setup();
		var value = Rnd.Str;
		var parts = GetParts(
			(Rnd.Str, new QueryParametersDictionary { { "Value", value } }),
			(Rnd.Str, new QueryParametersDictionary { { "Value", value } })
		);

		// Act
		var result = client.GetQuery(parts);

		// Assert
		result.AssertFailure(RepeatedMessage, "Value");
	}

	[Theory]
	[InlineData("P0")]
	[InlineData("p0")]
	public void Custom_Filter_Uses_Generated_Parameter_Name__Returns_Failure(string name)
	{
		// Arrange
		var (client, _) = Setup();
		var column = new Column(new TableName(Rnd.Str), Rnd.Str, Helpers.CreateInfoFromAlias());
		var parts = GetParts((Rnd.Str, new QueryParametersDictionary { { name, Rnd.Str } })) with
		{
			Where = ListF.Create<(IColumn, Compare, dynamic)>([(column, Compare.Equal, Rnd.Str)])
		};

		// Act
		var result = client.GetQuery(parts);

		// Assert
		result.AssertFailure(RepeatedMessage, name);
	}

	[Fact]
	public void Null_Parameter_Shares_Name__Returns_Failure()
	{
		// Arrange
		var (client, _) = Setup();
		var nullParam = new QueryParametersDictionary();
		nullParam.TryAdd(new { Value = (string?)null });
		var parts = GetParts(
			(Rnd.Str, new QueryParametersDictionary { { "Value", Rnd.Str } }),
			(Rnd.Str, nullParam)
		);

		// Act
		var result = client.GetQuery(parts);

		// Assert
		result.AssertFailure(RepeatedMessage, "Value");
	}

	[Fact]
	public void Different_Parameter_Names__Returns_All_Parameters()
	{
		// Arrange
		var (client, _) = Setup();
		var v0 = Rnd.Str;
		var v1 = Rnd.Str;
		var parts = GetParts(
			(Rnd.Str, new QueryParametersDictionary { { "Title", v0 } }),
			(Rnd.Str, new QueryParametersDictionary { { "Author", v1 } })
		);

		// Act
		var (_, param) = client.GetQuery(parts).Unwrap();

		// Assert
		Assert.Collection(param,
			x => { Assert.Equal("Title", x.Key); Assert.Equal(v0, x.Value); },
			x => { Assert.Equal("Author", x.Key); Assert.Equal(v1, x.Value); }
		);
	}
}
