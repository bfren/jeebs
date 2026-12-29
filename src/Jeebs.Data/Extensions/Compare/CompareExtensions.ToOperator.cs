// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Common.Exceptions;
using Jeebs.Data.Enums;

namespace Jeebs.Data;

public static partial class CompareExtensions
{
	/// <summary>
	/// Convert a <see cref="Compare"/> type to the SQL operator.
	/// </summary>
	/// <param name="this">Compare.</param>
	/// <returns>The SQL operator, such as <c>=</c> or <c>NOT IN</c>.</returns>
	/// <exception cref="UnrecognisedSearchOperatorException"><paramref name="this"/> is not a known <see cref="Compare"/>.</exception>
	public static string ToOperator(this Compare @this) =>
		@this switch
		{
			Compare.Equal =>
				"=",

			Compare.NotEqual =>
				"!=",

			Compare.Like =>
				"LIKE",

			Compare.LessThan =>
				"<",

			Compare.LessThanOrEqual =>
				"<=",

			Compare.MoreThan =>
				">",

			Compare.MoreThanOrEqual =>
				">=",

			Compare.In =>
				"IN",

			Compare.NotIn =>
				"NOT IN",

			Compare.Is =>
				"IS",

			Compare.IsNot =>
				"IS NOT",

			_ =>
				throw new UnrecognisedSearchOperatorException(@this)
		};
}
