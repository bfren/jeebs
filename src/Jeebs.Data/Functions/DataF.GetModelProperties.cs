// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Jeebs.Data.Attributes;

namespace Jeebs.Data.Functions;

public static partial class DataF
{
	/// <summary>
	/// Properties of models that have not been marked with <see cref="IgnoreAttribute"/>.
	/// </summary>
	private static ConcurrentDictionary<Type, IEnumerable<PropertyInfo>> PropertiesCache { get; } = new();

	/// <summary>
	/// Get all properties from a model not marked with <see cref="IgnoreAttribute"/>.
	/// </summary>
	/// <typeparam name="TModel">Model type.</typeparam>
	/// <returns>The model's public properties, without the ignored ones.</returns>
	public static IEnumerable<PropertyInfo> GetModelProperties<TModel>() =>
		PropertiesCache.GetOrAdd(typeof(TModel), static type =>
			(
				from p in type.GetProperties()
				where p.GetCustomAttribute<IgnoreAttribute>() is null
				select p
			)
			.ToArray()
		);
}
