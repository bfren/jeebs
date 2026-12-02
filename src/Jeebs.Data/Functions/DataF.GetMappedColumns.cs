// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Linq;
using System.Reflection;
using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.Data.Functions;

public static partial class DataF
{
	/// <summary>
	/// Get table columns that match entity properties (excluding those marked with <see cref="IgnoreAttribute"/>)
	/// as <see cref="Column"/> objects.
	/// </summary>
	/// <typeparam name="TTable">Table type.</typeparam>
	/// <typeparam name="TEntity">Entity type.</typeparam>
	/// <param name="table">Table object.</param>
	public static Result<ColumnList> GetColumns<TTable, TEntity>(TTable table)
		where TTable : ITable
		where TEntity : IWithId =>
		R.Try(
			() => from tableProperty in typeof(TTable).GetProperties()
				  join entityProperty in typeof(TEntity).GetProperties() on tableProperty.Name equals entityProperty.Name
				  let column = tableProperty.GetValue(table)?.ToString()
				  where tableProperty.GetCustomAttribute<IgnoreAttribute>() is null
				  select new Column
				  (
					  tblName: table.GetName(),
					  colName: column,
					  propertyInfo: tableProperty
				  ),
			e => ErrorGettingColumns(table, e)
		)
		.Map(
			x => new ColumnList(x)
		);

	[Failure("Error getting columns from table '{Table}'.")]
	private static partial Failure ErrorGettingColumns(object? table, Exception e);
}
