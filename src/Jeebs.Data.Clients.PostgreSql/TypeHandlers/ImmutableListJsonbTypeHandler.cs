// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;
using Jeebs.Functions;

namespace Jeebs.Data.Clients.PostgreSql.TypeHandlers;

/// <summary>
/// ImmutableList JsonbTypeHandler.
/// </summary>
/// <typeparam name="T">List item type.</typeparam>
public sealed class ImmutableListJsonbTypeHandler<T> : JsonbTypeHandler<ImmutableList<T>>
{
	/// <summary>
	/// Parse from list of string values and convert.
	/// </summary>
	/// <param name="value">JSON string.</param>
	public override ImmutableList<T> Parse(object value) =>
		value switch
		{
			string json =>
				ListF.Deserialise<T>(json),

			_ =>
				new()
		};
}
