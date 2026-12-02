// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;
using Jeebs.Data.Enums;
using Jeebs.Data.Map;

namespace Jeebs.Data.Query;

/// <summary>
/// An alternative method to <see cref="IQueryParts"/> for building a database query.
/// </summary>
/// <typeparam name="TId">Entity ID type.</typeparam>
public interface IQueryOptions<TId>
	where TId : class, IMonad, new()
{
	/// <summary>
	/// Gets the query ID.
	/// </summary>
	TId? Id { get; init; }

	/// <summary>
	/// Gets the query IDs.
	/// </summary>
	IImmutableList<TId> Ids { get; init; }

	/// <inheritdoc cref="IQueryParts.Sort"/>
	IImmutableList<(IColumn column, SortOrder order)> Sort { get; init; }

	/// <inheritdoc cref="IQueryParts.SortRandom"/>
	bool SortRandom { get; init; }

	/// <inheritdoc cref="IQueryParts.Maximum"/>
	ulong? Maximum { get; init; }

	/// <inheritdoc cref="IQueryParts.Skip"/>
	ulong Skip { get; init; }

	/// <summary>
	/// Convert the query options to <see cref="IQueryParts"/> for use in a database query.
	/// </summary>
	/// <typeparam name="TModel">Model type to use for selecting columns.</typeparam>
	Result<IQueryParts> ToParts<TModel>();
}
