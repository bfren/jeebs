// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;

namespace Jeebs;

public static partial class TypeExtensions
{
	/// <summary>
	/// True if reference type <paramref name="this"/> is a subclass of / implements <typeparamref name="T"/>
	/// (false for value types and for <typeparamref name="T"/> itself).
	/// </summary>
	/// <typeparam name="T">Base / interface type.</typeparam>
	/// <param name="this">Type to check.</param>
	/// <returns>Whether or not <paramref name="this"/> implements <typeparamref name="T"/>.</returns>
	public static bool Implements<T>(this Type @this) =>
		@this.Implements(typeof(T));

	/// <summary>
	/// True if reference type <paramref name="this"/> is a subclass of / implements <paramref name="type"/>
	/// (false for value types and for <paramref name="type"/> itself).
	/// </summary>
	/// <param name="this">Type to check.</param>
	/// <param name="type">Base / interface type.</param>
	/// <returns>Whether or not <paramref name="this"/> implements <paramref name="type"/>.</returns>
	public static bool Implements(this Type @this, Type type)
	{
		// Handle base object
		if (@this == typeof(object))
		{
			return false;
		}

		// Handle identical types
		if (@this == type)
		{
			return false;
		}

		// Handle value types
		if (@this.IsValueType)
		{
			return false;
		}

		// Simple checks
		if (@this.IsSubclassOf(type) || type.IsAssignableFrom(@this))
		{
			return true;
		}

		// Handle generic types
		if (type.IsGenericType)
		{
			return type.IsInterface switch
			{
				true =>
					@this.ImplementsGenericInterface(type),

				false =>
					@this.ImplementsGenericClass(type)
			};
		}

		return false;
	}
}
