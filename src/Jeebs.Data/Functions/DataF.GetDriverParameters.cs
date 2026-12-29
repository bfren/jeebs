// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using System.Linq;
using Jeebs.Data.Query;

namespace Jeebs.Data.Functions;

public static partial class DataF
{
	/// <summary>
	/// Get query parameters in the form a database driver can read.
	/// </summary>
	/// <param name="param">Query parameters.</param>
	/// <returns>
	/// A copy of <paramref name="param"/> with plain values if it is an <see cref="IQueryParametersDictionary"/>, where
	/// <see langword="null"/> replaces <c>None</c>, an array of these copies if it is a list of them, an empty object
	/// if it is <see langword="null"/>, otherwise <paramref name="param"/> itself.
	/// </returns>
	public static object GetDriverParameters(object? param) =>
		param switch
		{
			// drivers and the query cache don't understand Maybe, and only a null value is sent as NULL (#784)
			IQueryParametersDictionary dictionary =>
				dictionary.ToDictionary(p => p.Key, p => p.Value is Some<object>(var x) ? x : (object?)null),

			// Dapper runs a command once for each item in a list
			IEnumerable<IQueryParametersDictionary> list =>
				list.Select(GetDriverParameters).ToArray(),

			_ =>
				param ?? new object()
		};
}
