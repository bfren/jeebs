// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Text.Json;
using Jeebs.Config.Db;
using Jeebs.Data.Query;
using Jeebs.Logging;
using Rqlite.Client;

namespace Jeebs.Data.Clients.Rqlite.RqliteDb_Tests;

/// <summary>
/// The rqlite client must be given plain values, as it can't read <see cref="Maybe{T}"/> (#784).
/// </summary>
public class DriverParameters_Tests
{
	private static readonly QueryParametersDictionary Param =
		new() { { "Name", "value" }, { "Missing", M.None } };

	private static (RqliteDb db, IRqliteClient rqlite) Setup()
	{
		var rqlite = Substitute.For<IRqliteClient>();
		var factory = Substitute.For<IRqliteClientFactory>();
		factory.CreateClientWithDefaults().Returns(rqlite);
		factory.JsonOptions.Returns(new JsonSerializerOptions());

		var name = Rnd.Str;
		var config = new DbConfig { Connections = new() { [name] = new() { ConnectionString = string.Empty } } };
		var db = Substitute.ForPartsOf<RqliteDb>(factory, new RqliteDbClient(), config, Substitute.For<ILog>(), name);

		return (db, rqlite);
	}

	private static void AssertPlain(object? param)
	{
		var plain = Assert.IsType<Dictionary<string, object?>>(param);
		Assert.Equal("value", plain["Name"]);
		Assert.Null(plain["Missing"]);
	}

	[Fact]
	public async Task ExecuteAsync__Sends_Plain_Values()
	{
		// Arrange
		var (db, rqlite) = Setup();

		// Act
		_ = await db.ExecuteAsync(Rnd.Str, Param);

		// Assert
		var call = Assert.Single(rqlite.ReceivedCalls(), x => x.GetMethodInfo().Name == nameof(rqlite.ExecuteAsync));
		var commands = Assert.IsType<(string query, object param)[]>(call.GetArguments()[1]);
		AssertPlain(Assert.Single(commands).param);
	}

	[Fact]
	public async Task InsertAsync__Sends_Plain_Values()
	{
		// Arrange
		var (db, rqlite) = Setup();

		// Act
		_ = await db.InsertAsync<long>(Rnd.Str, Param);

		// Assert
		var call = Assert.Single(rqlite.ReceivedCalls(), x => x.GetMethodInfo().Name == nameof(rqlite.ExecuteAsync));
		AssertPlain(call.GetArguments()[1]);
	}

	[Fact]
	public async Task QueryAsync__Sends_Plain_Values()
	{
		// Arrange
		var (db, rqlite) = Setup();

		// Act
		_ = await db.QueryAsync<string>(Rnd.Str, Param);

		// Assert
		var call = Assert.Single(rqlite.ReceivedCalls(), x => x.GetMethodInfo().Name == nameof(rqlite.QueryAsync));
		AssertPlain(call.GetArguments()[1]);
	}

	[Fact]
	public async Task QuerySingleAsync__Sends_Plain_Values()
	{
		// Arrange
		var (db, rqlite) = Setup();

		// Act
		_ = await db.QuerySingleAsync<string>(Rnd.Str, Param);

		// Assert
		var call = Assert.Single(rqlite.ReceivedCalls(), x => x.GetMethodInfo().Name == nameof(rqlite.QueryAsync));
		AssertPlain(call.GetArguments()[1]);
	}
}
