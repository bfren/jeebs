// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Linq;
using System.Reflection;
using Jeebs.Data.Attributes;

namespace Jeebs.Data.Reflection;

/// <summary>
/// <see cref="PropertyInfo"/> extension methods.
/// </summary>
public static class PropertyInfoExtensions
{
	/// <summary>
	/// Returns true if the specified PropertyInfo has <see cref="IdAttribute"/>, <see cref="VersionAttribute"/>, <see cref="IgnoreAttribute"/>,
	/// <see cref="ComputedAttribute"/>, or <see cref="ReadonlyAttribute"/>
	/// </summary>
	/// <param name="this">PropertyInfo.</param>
	public static bool IsReadonly(this PropertyInfo @this)
	{
		if (!@this.CustomAttributes.Any())
		{
			return false;
		}

		var attr = from a in @this.GetCustomAttributes()
				   where a is IdAttribute or VersionAttribute or IgnoreAttribute or ComputedAttribute or ReadonlyAttribute
				   select a;

		return attr.Any();
	}
}
