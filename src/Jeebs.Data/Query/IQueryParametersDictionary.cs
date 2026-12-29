// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;

namespace Jeebs.Data.Query;

/// <summary>
/// Shorthand to make working with query parameters easier.
/// </summary>
public interface IQueryParametersDictionary : IDictionary<string, object?>
{
	/// <summary>
	/// Merge another <see cref="IQueryParametersDictionary"/> into this one.
	/// </summary>
	/// <param name="parameters">Parameters to merge.</param>
	/// <returns>
	/// <see langword="false"/> if a name is already in use, in which case that parameter and any after it are not
	/// added, otherwise <see langword="true"/>.
	/// </returns>
	bool Merge(IQueryParametersDictionary parameters);

	/// <summary>
	/// Add an anonymous object of parameters to the dictionary.
	/// Properties must be simple key/value pairs, and one with no value is added as <see langword="null"/>.
	/// </summary>
	/// <param name="parameters">Parameters to add.</param>
	/// <returns>
	/// <see langword="false"/> if <paramref name="parameters"/> is null, a primitive, a string or has no properties,
	/// or if a name is already in use, otherwise <see langword="true"/>.
	/// </returns>
	bool TryAdd(object? parameters);
}
