// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Linq.Expressions;
using System.Reflection;

namespace Jeebs.Reflection;

public static partial class LinqExpressionExtensions
{
	/// <summary>
	/// Return the member that <paramref name="expression"/> selects from the lambda's parameter, ignoring type
	/// conversions.
	/// </summary>
	/// <param name="expression">Expression body.</param>
	/// <returns>
	/// The member, or <see cref="None"/> if <paramref name="expression"/> does anything else, such as
	/// <c>!x.Foo</c> or <c>x.Foo.Bar</c>.
	/// </returns>
	private static Maybe<MemberInfo> GetMemberInfo(Expression expression) =>
		RemoveConversions(expression) switch
		{
			// the parameter is converted too when the property comes from an interface, e.g. in a generic method
			MemberExpression { Expression: Expression parent } member
				when RemoveConversions(parent) is ParameterExpression =>
				member.Member,

			_ =>
				M.None
		};

	/// <summary>
	/// Return the expression inside any type conversions, but not other operators: <c>!x.Foo</c> is a different value
	/// from <c>x.Foo</c>.
	/// </summary>
	/// <param name="expression">Expression.</param>
	/// <returns>The first expression that isn't a conversion.</returns>
	private static Expression RemoveConversions(Expression expression) =>
		expression switch
		{
			UnaryExpression
			{
				NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked or ExpressionType.TypeAs
			} conversion =>
				RemoveConversions(conversion.Operand),

			_ =>
				expression
		};
}
