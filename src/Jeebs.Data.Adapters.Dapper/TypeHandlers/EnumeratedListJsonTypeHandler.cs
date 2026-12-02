// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;

namespace Jeebs.Data.Adapters.Dapper.TypeHandlers;

/// <summary>
/// EnumeratedList TypeHandler.
/// </summary>
/// <typeparam name="T">Enumerated type.</typeparam>
public sealed class EnumeratedListJsonTypeHandler<T> : JsonTypeHandler<EnumeratedList<T>>
	where T : Enumerated
{
	/// <summary>
	/// Parse from list of string values and convert.
	/// </summary>
	/// <param name="xml">JSON string.</param>
	protected override EnumeratedList<T> Parse(string xml) =>
		EnumeratedList.Deserialise<T>(xml);
}
