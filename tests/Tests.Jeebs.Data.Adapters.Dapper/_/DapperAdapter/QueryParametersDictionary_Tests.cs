// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data;
using Dapper;
using Jeebs.Config.Db;
using Jeebs.Data.Clients.Sqlite;
using Jeebs.Data.Common;
using Jeebs.Data.Functions;
using Jeebs.Data.Query;
using Jeebs.Logging;

namespace Jeebs.Data.Adapters.Dapper.DapperAdapter_Tests;

/// <summary>
/// Runs queries on a real SQLite database, which needs no tables so can be in memory.
/// </summary>
public class QueryParametersDictionary_Tests
{
	public sealed class TestDb(IAdapter adapter) : Common.Db(
		new SqliteDbClient(adapter),
		new DbConnectionConfig { ConnectionString = "Data Source=:memory:" },
		Substitute.For<ILog>()
	);

	[Fact]
	public async Task None__Is_Sent_As_NULL()
	{
		// Arrange
		var db = new TestDb(new DapperAdapter());
		var name = Rnd.Str;
		var param = new QueryParametersDictionary { { "Name", name } };
		_ = param.TryAdd(new { Missing = (string?)null });

		// Act
		var result = await db.QuerySingleAsync<string>("SELECT @Name || COALESCE(@Missing, '-null')", param);

		// Assert
		Assert.Equal($"{name}-null", result.AssertOk());
	}

	[Fact]
	public async Task Parameter_With_Hidden_Value__Does_Not_Use_Cache()
	{
		// Arrange
		var cache = Substitute.For<ICacheService>();
		var db = new TestDb(new DapperAdapter(cache));
		var value = Rnd.Str;
		var param = new QueryParametersDictionary { { "Name", new DbString { Value = value } } };

		// Act
		var result = await db.QuerySingleAsync<string>("SELECT @Name", param);

		// Assert
		Assert.Equal(value, result.AssertOk());
		Assert.Empty(cache.ReceivedCalls());
	}

	[Fact]
	public async Task List_Of_Dictionaries__Runs_Command_For_Each()
	{
		// Arrange
		var adapter = new DapperAdapter();
		using var connection = new SqliteDbClient(adapter).GetConnection("Data Source=:memory:");
		await connection.OpenAsync(TestContext.Current.CancellationToken);
		using var transaction = await connection.BeginTransactionAsync(TestContext.Current.CancellationToken);
		_ = await adapter.ExecuteAsync(connection, transaction, "CREATE TABLE t (Name TEXT)", null, CommandType.Text);
		var param = DataF.GetDriverParameters(new[]
		{
			new QueryParametersDictionary { { "Name", Rnd.Str } },
			new QueryParametersDictionary { { "Name", M.None } }
		});

		// Act
		var result = await adapter.ExecuteAsync(
			connection, transaction, "INSERT INTO t (Name) VALUES (@Name)", param, CommandType.Text
		);

		// Assert
		Assert.Equal(2, result.AssertOk());
	}
}
