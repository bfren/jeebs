// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Map;

namespace Jeebs.Data.Clients.Rqlite;

public partial class RqliteDbClient
{
	/// <inheritdoc/>
	/// <remarks>
	/// Empty because rqlite returns the ID with the result of the insert.
	/// </remarks>
	protected override string InsertedIdQuery =>
		string.Empty;

	/// <inheritdoc/>
	protected override string GetRetrieveQuery(
		ITableName table,
		IColumnList columns,
		IColumn idColumn
	) =>
		$"{base.GetRetrieveQuery(table, columns, idColumn)} LIMIT 1";
}
