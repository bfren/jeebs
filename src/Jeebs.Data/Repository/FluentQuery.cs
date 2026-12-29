// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections.Generic;
using Jeebs.Data.Map;
using Jeebs.Data.Query;
using Jeebs.Logging;

namespace Jeebs.Data.Repository;

/// <inheritdoc cref="IFluentQuery{TEntity, TId}"/>
public sealed partial record class FluentQuery<TEntity, TId> : IFluentQuery<TEntity, TId>
	where TEntity : IWithId
	where TId : class, IMonad, new()
{
	/// <summary>
	/// Gets the database object.
	/// </summary>
	internal IDb Db { get; private init; }

	/// <summary>
	/// Gets the list of errors encountered while building.
	/// </summary>
	/// <remarks>
	/// Read-only because copies of the query share it: use <see cref="WithError(Failure)"/> to add an error (#766).
	/// </remarks>
	internal IReadOnlyList<Failure> Errors { get; init; }

	/// <summary>
	/// Gets the log (with the context of FluentQuery{TEntity, TId}).
	/// </summary>
	internal ILog Log { get; private init; }

	/// <summary>
	/// Gets the query parts - used to build the query.
	/// </summary>
	internal IQueryParts Parts { get; private init; }

	/// <summary>
	/// Gets the table that TEntity is mapped to.
	/// </summary>
	internal ITable Table { get; private init; }

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="db">Database instance.</param>
	/// <param name="mapper">IEntityMapper.</param>
	/// <param name="log">ILog (with the context of FluentQuery{TEntity, TId}).</param>
	internal FluentQuery(IDb db, IEntityMapper mapper, ILog log)
	{
		(Db, Log) = (db, log);

		(Table, Errors) = mapper.GetTableMapFor<TEntity>().Match<ITableMap, (ITable, IReadOnlyList<Failure>)>(
			fFail: f => (new NullTable(), [f]),
			fOk: x => (x.Table, [])
		);

		Parts = new QueryParts(Table);
	}

	/// <summary>
	/// Check the query can run: there were no errors while building it, and it has a WHERE clause.
	/// </summary>
	/// <param name="method">Name of the calling method (for the failure context).</param>
	/// <returns>A failure if the query can't run, otherwise null.</returns>
	internal Failure? CheckParts(string method)
	{
		// Errors are usually from converting a column alias to a column object
		if (Errors.Count > 0)
		{
			return QueryErrors(Errors).WithContext(nameof(FluentQuery<,>), method);
		}

		if (Parts.Where.Count == 0 && Parts.WhereCustom.Count == 0)
		{
			return NoPredicatesDefined().WithContext(nameof(FluentQuery<,>), method);
		}

		return null;
	}

	/// <summary>
	/// Return unchanged query.
	/// </summary>
	/// <returns>Original query.</returns>
	internal IFluentQuery<TEntity, TId> Unchanged() =>
		this;

	/// <summary>
	/// Add an error, so the query fails when it runs.
	/// </summary>
	/// <param name="error">The error to add.</param>
	/// <returns>A copy of the query with the error, so the original can still be used.</returns>
	internal IFluentQuery<TEntity, TId> WithError(Failure error) =>
		this with { Errors = [.. Errors, error] };

	/// <summary>
	/// Add an error for an alias selector that isn't a property, so the query fails when it runs.
	/// </summary>
	/// <returns>A copy of the query with the error, so the original can still be used.</returns>
	internal IFluentQuery<TEntity, TId> SelectorError() =>
		WithError(AliasSelectorNotFound());

	/// <summary>
	/// Update <see cref="Parts"/> with a new value.
	/// </summary>
	/// <param name="with">Function to perform the update.</param>
	/// <returns>Updated query.</returns>
	internal IFluentQuery<TEntity, TId> Update(Func<QueryParts, QueryParts> with) =>
		this with { Parts = with(new(Parts)) };

	[Failure("Query errors: {Errors}.")]
	private static partial Failure QueryErrors(IReadOnlyList<Failure> errors);

	[Failure("No predicates defined for WHERE clause.")]
	private static partial Failure NoPredicatesDefined();
}
