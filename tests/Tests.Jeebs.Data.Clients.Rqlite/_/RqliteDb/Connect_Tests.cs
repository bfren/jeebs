// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.Db;
using Jeebs.Logging;
using Rqlite.Client;

namespace Jeebs.Data.Clients.Rqlite.RqliteDb_Tests;

public class Connect_Tests
{
	private static RqliteDb Setup(IRqliteClientFactory factory, string connectionString)
	{
		var name = Rnd.Str;
		var config = new DbConfig { Connections = new() { [name] = new() { ConnectionString = connectionString } } };

		return Substitute.ForPartsOf<RqliteDb>(factory, new RqliteDbClient(), config, Substitute.For<ILog>(), name);
	}

	[Theory]
	[InlineData("")]
	[InlineData(" ")]
	public void No_Connection_String__Uses_Configured_Default_Client(string connectionString)
	{
		// Arrange - CreateClientWithDefaults() would ignore the app's rqlite configuration - #803
		var factory = Substitute.For<IRqliteClientFactory>();
		var client = Substitute.For<IRqliteClient>();
		factory.CreateClient().Returns(client);
		var db = Setup(factory, connectionString);

		// Act
		var result = db.Connect();

		// Assert
		Assert.Same(client, result);
	}

	[Fact]
	public void With_Connection_String__Uses_Named_Client()
	{
		// Arrange
		var name = Rnd.Str;
		var factory = Substitute.For<IRqliteClientFactory>();
		var client = Substitute.For<IRqliteClient>();
		factory.CreateClient(name).Returns(client);
		var db = Setup(factory, name);

		// Act
		var result = db.Connect();

		// Assert
		Assert.Same(client, result);
	}
}
