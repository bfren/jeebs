// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Enums;

namespace Jeebs.Data.Repository.FluentQuery_Tests;

public class Where_Tests0 : FluentQuery_Tests
{
	[Fact]
	public void Query_Errors__Does_Not_Add_Clause__Returns_Original_Query()
	{
		// Arrange
		var (query, _) = Setup();
		query = query with { Errors = [R.Fail(Rnd.Str)] };

		// Act
		var result = query.Where(Rnd.Str, Rnd.Guid);

		// Assert
		var fluent = Assert.IsType<FluentQuery<TestEntity, TestId>>(result);
		Assert.Empty(fluent.Parts.Where);
		Assert.Same(query, fluent);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void Clause_Null_Or_Whitespace__Adds_Error__Returns_New_Query(string? clause)
	{
		// Arrange
		var (query, _) = Setup();

		// Act
		var result = query.Where(clause!, Rnd.Lng);

		// Assert
		var fluent = Assert.IsType<FluentQuery<TestEntity, TestId>>(result);
		Assert.Empty(fluent.Parts.Where);
		Assert.NotSame(query, fluent);
		var single = Assert.Single(fluent.Errors);
		Assert.Equal("Trying to add empty clause to WHERE.", single.Message);
	}

	[Theory]
	[InlineData(null)]
	[InlineData(true)]
	[InlineData(42)]
	[InlineData(42L)]
	[InlineData('n')]
	[InlineData("invalid")]
	public void Unable_To_Add_Parameters__Adds_Error__Returns_New_Query(object? param)
	{
		// Arrange
		var (query, _) = Setup();

		// Act
		var result = query.Where(Rnd.Str, param!);

		// Assert
		var fluent = Assert.IsType<FluentQuery<TestEntity, TestId>>(result);
		Assert.Empty(fluent.Parts.Where);
		Assert.NotSame(query, fluent);
		var single = Assert.Single(fluent.Errors);
		Assert.Equal("Unable to add parameters to WHERE.", single.Message);
	}

	[Fact]
	public void Adds_Clause_And_Parameters()
	{
		// Arrange
		var (query, v) = Setup();
		var clause = Rnd.Str;
		var v0 = Rnd.Lng;
		var v1 = Rnd.Guid;
		var v2 = Rnd.Str;
		var param = new { A = v0, B = v1, C = v2 };

		// Act
		var result = query.Where(clause, param);

		// Assert
		var fluent = Assert.IsType<FluentQuery<TestEntity, TestId>>(result);
		var single = Assert.Single(fluent.Parts.WhereCustom);
		Assert.Equal(clause, single.clause);
		Assert.Collection(single.parameters,
			y =>
			{
				Assert.Equal(nameof(param.A), y.Key);
				Assert.Equal(v0, y.Value);
			},
			y =>
			{
				Assert.Equal(nameof(param.B), y.Key);
				Assert.Equal(v1, y.Value);
			},
			y =>
			{
				Assert.Equal(nameof(param.C), y.Key);
				Assert.Equal(v2, y.Value);
			}
		);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public async Task Clause_Null_Or_Whitespace__Original_Query_Still_Runs(string? clause)
	{
		// Arrange
		var (query, _) = Setup();
		var original = Assert.IsType<FluentQuery<TestEntity, TestId>>(query.Where(x => x.Foo, Compare.Equal, Rnd.Str));

		// Act
		_ = original.Where(clause!, Rnd.Lng);
		var result = await original.CountAsync();

		// Assert
		Assert.Empty(original.Errors);
		result.AssertOk();
	}

	[Fact]
	public async Task Unable_To_Add_Parameters__Original_Query_Still_Runs()
	{
		// Arrange
		var (query, _) = Setup();
		var original = Assert.IsType<FluentQuery<TestEntity, TestId>>(query.Where(x => x.Foo, Compare.Equal, Rnd.Str));

		// Act
		_ = original.Where(Rnd.Str, Rnd.Lng);
		var result = await original.CountAsync();

		// Assert
		Assert.Empty(original.Errors);
		result.AssertOk();
	}
}
