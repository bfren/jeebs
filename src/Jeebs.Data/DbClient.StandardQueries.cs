// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Map;

namespace Jeebs.Data;

public abstract partial class DbClient : IDbClient
{
	/// <summary>
	/// Gets the query (without a terminator) that returns the ID of the row just inserted, e.g. 'SELECT LASTVAL()',
	/// or an empty string if the database returns it without a query.
	/// </summary>
	// abstract, not virtual with an empty default, so a client that forgets it fails to build instead of inserting
	// rows without returning their IDs - #721
	protected abstract string InsertedIdQuery { get; }

	/// <inheritdoc/>
	public Result<string> GetCreateQuery<TEntity>()
		where TEntity : IWithId =>
		EntityMapper
			.GetTableMapFor<TEntity>()
			.Map(
				x => GetCreateQuery(x.Name, x.Columns)
			);

	/// <inheritdoc cref="GetCreateQuery{TEntity}"/>
	/// <param name="table">Table name.</param>
	/// <param name="columns">List of mapped columns.</param>
	protected virtual string GetCreateQuery(
		ITableName table,
		IColumnList columns
	)
	{
		// Get columns
		var (col, par) = GetColumnsForCreateQuery(columns);

		// Build query
		var sql = $"INSERT INTO {Escape(table)} {JoinList(col, true)} VALUES {JoinList(par, true)}";

		// Add query to return the ID - the semicolons separate the two statements, so are needed by every database
		return (InsertedIdQuery.Length > 0) switch
		{
			true =>
				$"{sql}; {InsertedIdQuery};",

			false =>
				$"{sql}{QueryTerminator}"
		};
	}

	/// <inheritdoc/>
	public Result<string> GetRetrieveQuery<TEntity, TModel>()
		where TEntity : IWithId =>
		(
			from map in EntityMapper.GetTableMapFor<TEntity>()
			from columns in Extract<TModel>.From(map.Table)
			select (map, columns)
		)
		.Map(
			x => GetRetrieveQuery(x.map.Name, x.columns, x.map.IdColumn)
		);

	/// <inheritdoc cref="GetRetrieveQuery{TEntity, TModel}()"/>
	/// <param name="table">Table name.</param>
	/// <param name="columns">List of columns to select.</param>
	/// <param name="idColumn">ID column for predicate.</param>
	protected virtual string GetRetrieveQuery(
		ITableName table,
		IColumnList columns,
		IColumn idColumn
	)
	{
		// Get columns
		var col = GetColumnsForRetrieveQuery(columns);

		// Build and return query
		return
			$"SELECT {JoinList(col, false)} " +
			$"FROM {Escape(table)} " +
			$"WHERE {Escape(idColumn)} = {GetParamRef(nameof(IWithId.Id))}{QueryTerminator}"
		;
	}

	/// <inheritdoc/>
	public Result<string> GetUpdateQuery<TEntity, TModel>()
		where TEntity : IWithId =>
		(
			from map in EntityMapper.GetTableMapFor<TEntity>()
			from columns in Extract<TModel>.From(map.Table)
			select (map, columns)
		)
		.Map(
			x => typeof(TEntity).Implements<IWithVersion>() switch
			{
				false =>
					GetUpdateQuery(x.map.Name, x.columns, x.map.IdColumn),

				true =>
					GetUpdateQuery(x.map.Name, x.columns, x.map.IdColumn, x.map.VersionColumn),
			}
		);

	/// <inheritdoc cref="GetUpdateQuery(ITableName, IColumnList, IColumn, IColumn)"/>
	protected virtual string GetUpdateQuery(
		ITableName table,
		IColumnList columns,
		IColumn idColumn
	) =>
		GetUpdateQuery(table, columns, idColumn, null);

	/// <inheritdoc cref="GetUpdateQuery{TEntity, TModel}"/>
	/// <param name="table">Table name.</param>
	/// <param name="columns">List of columns to update.</param>
	/// <param name="idColumn">ID column for predicate.</param>
	/// <param name="versionColumn">Version column for predicate.</param>
	protected virtual string GetUpdateQuery(
		ITableName table,
		IColumnList columns,
		IColumn idColumn,
		IColumn? versionColumn
	)
	{
		// Get set list
		var set = GetSetListForUpdateQuery(columns);

		// Add version
		AddVersionToSetList(set, versionColumn);

		// Begin query
		var sql =
			$"UPDATE {Escape(table)} " +
			$"SET {JoinList(set, false)} " +
			$"WHERE {Escape(idColumn)} = {GetParamRef(nameof(IWithId.Id))}"
		;

		// Add WHERE Version
		sql = AddVersionToWhere(sql, versionColumn);

		// Return query
		return $"{sql}{QueryTerminator}";
	}

	/// <inheritdoc/>
	public Result<string> GetDeleteQuery<TEntity>()
		where TEntity : IWithId =>
		EntityMapper.GetTableMapFor<TEntity>().Map(
			x => typeof(TEntity).Implements<IWithVersion>() switch
			{
				false =>
					GetDeleteQuery(x.Name, x.IdColumn),

				true =>
					GetDeleteQuery(x.Name, x.IdColumn, x.VersionColumn),
			}
		);

	/// <inheritdoc cref="GetDeleteQuery(ITableName, IColumn, IColumn?)"/>
	protected virtual string GetDeleteQuery(
		ITableName table,
		IColumn idColumn
	) =>
		GetDeleteQuery(table, idColumn, null);

	/// <inheritdoc cref="GetDeleteQuery{TEntity}"/>
	/// <param name="table">Table name.</param>
	/// <param name="idColumn">ID column for predicate.</param>
	/// <param name="versionColumn">Version column for predicate.</param>
	protected virtual string GetDeleteQuery(
		ITableName table,
		IColumn idColumn,
		IColumn? versionColumn
	)
	{
		// Begin query
		var sql =
			$"DELETE FROM {Escape(table)} " +
			$"WHERE {Escape(idColumn)} = {GetParamRef(nameof(IWithId.Id))}"
		;

		// Add WHERE Version
		sql = AddVersionToWhere(sql, versionColumn);

		// Return query
		return $"{sql}{QueryTerminator}";
	}

	#region Testing

	internal string GetCreateQueryTest(ITableName table, IColumnList columns) =>
		GetCreateQuery(table, columns);

	internal string GetRetrieveQueryTest(ITableName table, IColumnList columns, IColumn idColumn) =>
		GetRetrieveQuery(table, columns, idColumn);

	internal string GetUpdateQueryTest(ITableName table, IColumnList columns, IColumn idColumn) =>
		GetUpdateQuery(table, columns, idColumn);

	internal string GetUpdateQueryTest(ITableName table, IColumnList columns, IColumn idColumn, IColumn? versionColumn) =>
		GetUpdateQuery(table, columns, idColumn, versionColumn);

	internal string GetDeleteQueryTest(ITableName table, IColumn idColumn) =>
		GetDeleteQuery(table, idColumn);

	internal string GetDeleteQueryTest(ITableName table, IColumn idColumn, IColumn? versionColumn) =>
		GetDeleteQuery(table, idColumn, versionColumn);

	#endregion Testing
}
