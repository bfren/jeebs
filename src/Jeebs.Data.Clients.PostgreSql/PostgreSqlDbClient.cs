// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using System.Data.Common;
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Data.Common;
using Jeebs.Data.Enums;
using Jeebs.Data.Map;
using Npgsql;

namespace Jeebs.Data.Clients.PostgreSql;

/// <inheritdoc cref="IDbClient"/>
public partial class PostgreSqlDbClient : Common.DbClient
{
	/// <summary>
	/// Create instance using DapperAdapter with no query cache (the Auth client is always built this way).
	/// </summary>
	public PostgreSqlDbClient() : base(new DapperAdapter(new PostgreSqlDbTypeMapper())) { }

	/// <summary>
	/// Create instance using DapperAdapter - DI passes the app's <see cref="ICacheService"/>.
	/// </summary>
	/// <param name="cache">Query cache.</param>
	public PostgreSqlDbClient(ICacheService cache) : base(new DapperAdapter(new PostgreSqlDbTypeMapper(), cache)) { }

	/// <summary>
	/// For testing - inject IAdapter.
	/// </summary>
	/// <param name="adapter">IAdapter.</param>
	internal PostgreSqlDbClient(IAdapter adapter) : base(adapter) { }

	/// <inheritdoc/>
	public override DbConnection GetConnection(string connectionString) =>
		new NpgsqlConnection(connectionString);

	/// <inheritdoc/>
	public override string Escape(ITableName table) =>
		table.GetFullName(s => s);

	/// <inheritdoc/>
	public override string Escape(ITableName table, string column) =>
		Escape(table) + "." + column;

	/// <inheritdoc/>
	public override string Escape(IColumn column, bool withAlias) =>
		withAlias switch
		{
			true =>
				column.ColName + " AS " + Escape(column.ColAlias),

			false =>
				column.ColName
		};

	/// <inheritdoc/>
	public override string EscapeWithTable(IColumn column, bool withAlias) =>
		withAlias switch
		{
			true =>
				Escape(column.TblName, column.ColName) + " AS " + Escape(column.ColAlias),

			false =>
				Escape(column.TblName, column.ColName)
		};

	/// <inheritdoc/>
	public override string Escape(string obj) =>
		@$"""{obj}""";

	/// <inheritdoc/>
	public override string GetOperator(Compare cmp) =>
		cmp.ToOperator();

	/// <inheritdoc/>
	public override string GetParamRef(string paramName) =>
		$"@{paramName}";

	/// <inheritdoc/>
	public override string JoinList(List<string> objects, bool wrap)
	{
		var list = string.Join(", ", objects);
		return wrap switch
		{
			true =>
				$"({list})",

			false =>
				list
		};
	}
}
