// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Jeebs.Data.Common;

namespace Jeebs.Data.Adapters.Dapper;

/// <summary>
/// Dapper database adapter.
/// </summary>
public sealed partial class DapperAdapter : IAdapter
{
	/// <inheritdoc/>
	public ITypeMapper Mapper { get; init; }

	/// <summary>
	/// Gets the caching service - a <see cref="NullCacheService"/> when there is no cache.
	/// </summary>
	private ICacheService Cache { get; init; }

	/// <summary>
	/// Gets a default instance of the adapter.
	/// </summary>
	public static DapperAdapter DefaultInstance =>
		new();

	/// <summary>
	/// Use the default mapper and no cache.
	/// </summary>
	public DapperAdapter() : this(DapperTypeMapper.Instance, new NullCacheService()) { }

	/// <summary>
	/// Use the default mapper - DI uses this when only an ICacheService is registered.
	/// </summary>
	/// <param name="cache">ICacheService.</param>
	public DapperAdapter(ICacheService cache) : this(DapperTypeMapper.Instance, cache) { }

	/// <summary>
	/// Use no cache - DI uses this when only an ITypeMapper is registered.
	/// </summary>
	/// <param name="mapper">ITypeMapper.</param>
	public DapperAdapter(ITypeMapper mapper) : this(mapper, new NullCacheService()) { }

	/// <summary>
	/// Inject dependencies.
	/// </summary>
	/// <param name="mapper">ITypeMapper.</param>
	/// <param name="cache">ICacheService.</param>
	public DapperAdapter(ITypeMapper mapper, ICacheService? cache) =>
		(Mapper, Cache) = (mapper, cache ?? new NullCacheService());

	/// <inheritdoc/>
	public Task<Result<int>> ExecuteAsync(IDbConnection connection, IDbTransaction transaction, string query, object? param, CommandType type) =>
		R.TryAsync(
			() => connection.ExecuteAsync(query, param, transaction, commandType: type),
			ex => Fail(nameof(ExecuteAsync), ex, query)
		);

	/// <inheritdoc/>
	public Task<Result<T>> ExecuteAsync<T>(IDbConnection connection, IDbTransaction transaction, string query, object? param, CommandType type) =>
		R.TryAsync(
			() => connection.ExecuteScalarAsync<T>(query, param, transaction, commandType: type),
			ex => Fail(nameof(ExecuteAsync), ex, query)
		)
		.BindAsync(
			x => x switch
			{
				T =>
					R.Wrap(x),

				_ =>
					ExecutionReturnedNull(query)
			}
		);

	/// <inheritdoc/>
	public Task<Result<IEnumerable<T>>> QueryAsync<T>(IDbConnection connection, IDbTransaction? transaction, string query, object? param, CommandType type) =>
		R.TryAsync(
			() => CacheUnlessInTransaction(connection, transaction, query, param,
				() => connection.QueryAsync<T>(query, param, transaction, commandType: type)
			),
			ex => Fail(nameof(QueryAsync), ex, query)
		);

	/// <inheritdoc/>
	public Task<Result<T>> QuerySingleAsync<T>(IDbConnection connection, IDbTransaction? transaction, string query, object? param, CommandType type) =>
		R.TryAsync(
			() => CacheUnlessInTransaction(connection, transaction, query, param,
				() => connection.QuerySingleAsync<T>(query, param, transaction, commandType: type)
			),
			ex => Fail(nameof(QuerySingleAsync), ex, query)
		);

	/// <summary>
	/// Run <paramref name="fetch"/> through the cache, except inside a transaction: a read there can see
	/// rows that are not committed yet (and may be rolled back), so caching it would serve them to others.
	/// Parameters that can't be part of the cache key skip the cache too (see <see cref="CanCache"/>).
	/// </summary>
	/// <typeparam name="T">Query return value type.</typeparam>
	/// <param name="connection">Database connection.</param>
	/// <param name="transaction">[Optional] Database transaction.</param>
	/// <param name="query">Query text.</param>
	/// <param name="param">Query parameters.</param>
	/// <param name="fetch">Function to run the query.</param>
	private Task<T> CacheUnlessInTransaction<T>(IDbConnection connection, IDbTransaction? transaction, string query, object? param, Func<Task<T>> fetch) =>
		transaction is null && CanCache(param)
			? Cache.GetOrCreateAsync(CacheKey(connection, query), param, fetch)
			: fetch();

	/// <summary>
	/// Check whether <paramref name="param"/> can be part of a cache key. Dapper's own parameter types hide their
	/// values when they are serialised, so queries with different values would share a cache entry (#755).
	/// </summary>
	/// <param name="param">Query parameters.</param>
	/// <returns>
	/// <see langword="false"/> if <paramref name="param"/> is an <see cref="SqlMapper.IDynamicParameters"/> or
	/// contains an <see cref="SqlMapper.ICustomQueryParameter"/>, otherwise <see langword="true"/>.
	/// </returns>
	internal static bool CanCache(object? param) =>
		param switch
		{
			null =>
				true,

			SqlMapper.IDynamicParameters =>
				false,

			IEnumerable<KeyValuePair<string, object>> dictionary =>
				!dictionary.Any(p => p.Value is SqlMapper.ICustomQueryParameter),

			// Dapper also goes by the declared type - reading the values could throw on a property the query doesn't use
			_ =>
				!param.GetType().GetProperties().Any(
					p => typeof(SqlMapper.ICustomQueryParameter).IsAssignableFrom(p.PropertyType)
				)
		};

	/// <summary>
	/// Prefix <paramref name="query"/> with a hash of the connection string, so databases sharing a
	/// cache don't share entries - hashed so passwords never appear in a cache key.
	/// </summary>
	/// <param name="connection">Database connection.</param>
	/// <param name="query">Query text.</param>
	internal static string CacheKey(IDbConnection connection, string query) =>
		$"{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(connection.ConnectionString)))}:{query}";

	private static Failure Fail(string function, Exception exception, string query) =>
		// parameters are left out because they can hold secrets (e.g. password hashes)
		ErrorExecutingQuery(query, exception)
			.WithContext(nameof(DapperAdapter), function);

	[Failure("Execution returned null value for query '{Query}'.")]
	private static partial Failure ExecutionReturnedNull(string query);

	[Failure("Error executing query '{Query}'.")]
	private static partial Failure ErrorExecutingQuery(string query, Exception e);
}
