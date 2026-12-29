// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Linq.Expressions;

namespace Jeebs.Reflection.LinqExtensions_Tests;

public class GetPropertyInfo_Tests
{
	[Fact]
	public void Property_Exists_Returns_Some_With_PropertyInfo()
	{
		// Arrange
		Expression<Func<Test, int>> expr = t => t.MyProperty;

		// Act
		var result = expr.GetPropertyInfo();

		// Assert
		var some = result.AssertSome();
		Assert.IsType<PropertyInfo<Test, int>>(some);
	}

	[Fact]
	public void Property_Does_Not_Exist_Returns_None()
	{
		// Arrange
		Expression<Func<Test, int>> expr = _ => Rnd.Int;

		// Act
		var result = expr.GetPropertyInfo();

		// Assert
		result.AssertNone();
	}

	public static TheoryData<Expression<Func<Test, object?>>> Not_A_Plain_Property() =>
		new(
			t => t.Child.MyProperty,
			t => new Test().MyProperty,
			t => t.MyProperty.ToString()
		);

	// the first two used to return the property they name, so a query filtered by the wrong column
	[Theory]
	[MemberData(nameof(Not_A_Plain_Property), DisableDiscoveryEnumeration = true)]
	public void Not_A_Plain_Property__Returns_None(Expression<Func<Test, object?>> expr)
	{
		// Act
		var result = expr.GetPropertyInfo();

		// Assert
		result.AssertNone();
	}

	// 'object' would wrap these in a conversion, which was never read as a property
	[Fact]
	public void Operator_On_Property__Returns_None()
	{
		// Arrange
		Expression<Func<Test, bool>> not = t => !t.IsActive;
		Expression<Func<Test, int>> negative = t => -t.MyProperty;

		// Act
		var r0 = not.GetPropertyInfo();
		var r1 = negative.GetPropertyInfo();

		// Assert
		r0.AssertNone();
		r1.AssertNone();
	}

	public static TheoryData<Expression<Func<Test, object?>>> Converted_Property() =>
		new(
			t => t.MyProperty,
			t => (long)t.MyProperty,
			t => ((ITest)t).MyProperty
		);

	[Theory]
	[MemberData(nameof(Converted_Property), DisableDiscoveryEnumeration = true)]
	public void Converted_Property__Returns_Some(Expression<Func<Test, object?>> expr)
	{
		// Act
		var result = expr.GetPropertyInfo();

		// Assert
		var some = result.AssertSome();
		Assert.Equal(nameof(Test.MyProperty), some.Name);
	}

	public interface ITest
	{
		int MyProperty { get; }
	}

	public class Test : ITest
	{
		public int MyProperty { get; set; }

		public bool IsActive { get; set; }

		public Test Child =>
			new();
	}
}
