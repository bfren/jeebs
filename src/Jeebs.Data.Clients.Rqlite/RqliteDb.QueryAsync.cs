// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;
using Jeebs.Collections;
using Jeebs.Data.Functions;
using Jeebs.Data.Query;

namespace Jeebs.Data.Clients.Rqlite;

public abstract partial class RqliteDb : Db
{
	/// <inheritdoc/>
	public override async Task<Result<IEnumerable<T>>> QueryAsync<T>(string query, object? param)
	{
		using var c = Connect();
		var parameters = DataF.GetDriverParameters(param);

		// rqlite returns each row as a JSON object, so a single value (e.g. a count) has to be taken out of its column
		return IsSingleValue<T>() switch
		{
			true =>
				await c.QueryAsync<Dictionary<string, T>>(query, parameters)
					.MapAsync(x => x.Select(row => row.Values.First())),

			false =>
				await c.QueryAsync<T>(query, parameters)
					.MapAsync(x => x.AsEnumerable())
		};
	}

	/// <inheritdoc/>
	public override Task<Result<IEnumerable<T>>> QueryAsync<T>(IQueryParts parts) =>
		from q in Client.GetQuery(parts)
		from r in QueryAsync<T>(q.query, q.param)
		select r;

	/// <inheritdoc/>
	public override Task<Result<IEnumerable<T>>> QueryAsync<T>(Func<IQueryBuilder, IQueryBuilderWithFrom> builder) =>
		from p in DataF.BuildQuery<T>(builder)
		from r in QueryAsync<T>(p)
		select r;

	/// <inheritdoc/>
	public override Task<Result<IPagedList<T>>> QueryAsync<T>(ulong page, Func<IQueryBuilder, IQueryBuilderWithFrom> builder) =>
		from p in DataF.BuildQuery<T>(builder)
		from r in QueryAsync<T>(page, p)
		select r;

	/// <summary>
	/// Check whether <typeparamref name="T"/> is read from one JSON value, such as a number, string, date or ID,
	/// and not from an object with properties.
	/// </summary>
	/// <typeparam name="T">Query return value type.</typeparam>
	private bool IsSingleValue<T>()
	{
		// these can hold any JSON, so they are given the whole row
		if (typeof(T) == typeof(object) || typeof(T) == typeof(JsonElement) || typeof(T) == typeof(JsonDocument)
			|| typeof(T).IsAssignableTo(typeof(JsonNode)))
		{
			return false;
		}

		// GetTypeInfo throws if the options haven't been used yet, so prepare them as the first request would
		Factory.JsonOptions.MakeReadOnly(populateMissingResolver: true);

		// it also throws if T can't be read from JSON: the request will fail for the same reason, so leave it to that
		return R.Try(() => Factory.JsonOptions.GetTypeInfo<T>().Kind == JsonTypeInfoKind.None).UnwrapOr(false);
	}
}
