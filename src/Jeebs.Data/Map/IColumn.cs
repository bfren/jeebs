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
	/// Gets the table name.
	/// </summary>
	ITableName TblName { get; }

	/// <summary>
	/// Gets the column name.
	/// </summary>
	string ColName { get; }

	/// <summary>
	/// Gets the column alias.
	/// </summary>
	string ColAlias { get; }

	/// <summary>
	/// Gets the entity property.
	/// </summary>
	PropertyInfo PropertyInfo { get; }
}
