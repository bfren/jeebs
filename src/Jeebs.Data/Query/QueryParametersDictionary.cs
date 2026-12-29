// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Jeebs.Functions;
using Jeebs.Reflection;

namespace Jeebs.Data.Query;

/// <inheritdoc cref="IQueryParametersDictionary"/>
/// <remarks>
/// Names that a database could read as the same parameter count as one name: they are compared without case, and
/// without the <c>@</c>, <c>:</c> or <c>?</c> prefix.
/// </remarks>
public sealed class QueryParametersDictionary : Dictionary<string, object?>, IQueryParametersDictionary
{
	/// <summary>
	/// Create an empty dictionary.
	/// </summary>
	public QueryParametersDictionary() : base(new NameComparer()) { }

	/// <inheritdoc/>
	public bool Merge(IQueryParametersDictionary parameters)
	{
		foreach (var p in parameters)
		{
			if (ContainsKey(p.Key))
			{
				return false;
			}

			Add(p.Key, p.Value);
		}

		return true;
	}

	/// <inheritdoc/>
	public bool TryAdd(object? parameters)
	{
		// Stop null / int / long / char / etc being added as parameters -
		// 'parameters' should be a class or anonymous object
		if (parameters?.GetType().IsPrimitive != false || parameters is string)
		{
			return false;
		}
		// Merge another IQueryParameters with this one
		else if (parameters is IQueryParametersDictionary queryParameters)
		{
			return Merge(queryParameters);
		}
		// Handle anonymous / standard objects
		else if (getProperties() is var objectProperties && objectProperties.Any())
		{
			foreach (var p in objectProperties)
			{
				var name = p.Name;
				if (ContainsKey(name))
				{
					return false;
				}

				// keep null values: without them a clause could use another clause's parameter (#758)
				Add(name, p.GetValue(parameters));
			}

			return true;
		}

		return false;

		// Get all publicly-readable properties
		IEnumerable<PropertyInfo> getProperties() =>
			from p in parameters.GetProperties()
			where p.MemberType == MemberTypes.Property
			&& p.GetMethod?.IsPublic == true
			&& p.GetMethod?.GetParameters().Length == 0 // exclude index get accessors e.g. this[1]
			select p;
	}

	/// <summary>
	/// Return the parameter count followed by each key = value pair, or '(Empty)'.
	/// </summary>
	public override string ToString()
	{
		if (Count == 0)
		{
			return "(Empty)";
		}

		var str = $"{Count}";
		foreach (var (key, value) in this)
		{
			str += $", {key} = {value}";
		}

		return str;
	}

	/// <summary>
	/// Don't change parameter names when serialising to JSON.
	/// </summary>
	internal static JsonSerializerOptions JsonSerializerOptions
	{
		get
		{
			var options = JsonF.CopyOptions();
			options.DictionaryKeyPolicy = null;
			options.PropertyNamingPolicy = null;
			return options;
		}
	}

	/// <summary>
	/// Compares parameter names as Dapper and the database drivers do. Dapper removes the prefix, and the MySQL,
	/// PostgreSQL and SQL Server drivers ignore case, so the second of two such names replaces the first (#758).
	/// </summary>
	private sealed class NameComparer : IEqualityComparer<string>
	{
		/// <inheritdoc/>
		public bool Equals(string? x, string? y) =>
			RemovePrefix(x).Equals(RemovePrefix(y), StringComparison.OrdinalIgnoreCase);

		/// <inheritdoc/>
		public int GetHashCode(string obj) =>
			string.GetHashCode(RemovePrefix(obj), StringComparison.OrdinalIgnoreCase);

		private static ReadOnlySpan<char> RemovePrefix(string? name) =>
			name is ['@' or ':' or '?', ..] ? name.AsSpan(1) : name;
	}
}
