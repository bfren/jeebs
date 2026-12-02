// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Reflection;

namespace Jeebs.Data.Map;

/// <summary>
/// Holds information about a mapped column.
/// </summary>
public interface IColumn
{
	/// <summary>
	/// Table Name.
	/// </summary>
	ITableName TblName { get; }

	/// <summary>
	/// Column Name.
	/// </summary>
	string ColName { get; }

	/// <summary>
	/// Column Alias.
	/// </summary>
	string ColAlias { get; }

	/// <summary>
	/// Entity Property.
	/// </summary>
	PropertyInfo PropertyInfo { get; }
}
