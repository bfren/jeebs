// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Linq.Expressions;
using Jeebs.Reflection;
using NSubstitute.Core;

namespace Jeebs.Data.Testing.Query;

public static partial class FluentQueryHelper
{
	/// <inheritdoc cref="AssertWhereNotIn{TEntity, TValue}(ICall, string, TValue[])"/>
	public static void AssertWhereNotIn<TEntity, TValue>(
		ICall call,
		Expression<Func<TEntity, TValue>> expectedProperty,
		TValue[] expectedValues
	) =>
		AssertWhereNotIn<TEntity, TValue>(
			call,
			expectedProperty.GetPropertyInfo().Unsafe().Unwrap().Name,
			expectedValues
		);

	/// <summary>
	/// Validate a call to <see cref="Repository.IFluentQuery{TEntity, TId}.WhereNotIn{TValue}(Expression{Func{TEntity, TValue}}, IEnumerable{TValue})"/>.
	/// </summary>
	/// <typeparam name="TEntity">Entity type.</typeparam>
	/// <typeparam name="TValue">Property value type.</typeparam>
	/// <param name="call">Call.</param>
	/// <param name="expectedProperty">Expected property.</param>
	/// <param name="expectedValues">Expected values.</param>
	public static void AssertWhereNotIn<TEntity, TValue>(ICall call, string expectedProperty, TValue[] expectedValues)
	{
		// Check the method
		AssertMethodName(call, nameof(IFake.WhereNotIn));

		// Check the generic arguments
		AssertGenericArgument<TValue>(call);

		// Check each parameters
		AssertCollection(call.GetArguments(),

			// Check that the correct property is being used
			actualProperty => AssertPropertyExpression<TEntity, TValue>(expectedProperty, actualProperty),

			// Check that the correct values are being used
			// WhereNotIn takes any IEnumerable, so compare the values rather than the collection type
			actualValue => AssertEqualType(expectedValues, actualValue is IEnumerable<TValue> values ? values.ToArray() : actualValue)
		);
	}
}
