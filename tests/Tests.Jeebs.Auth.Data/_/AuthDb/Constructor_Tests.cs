// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.Db;
using Jeebs.Logging;
using Microsoft.Extensions.Options;

namespace Jeebs.Auth.Data.AuthDb_Tests;

public class Constructor_Tests
{
	[Fact]
	public void Uses_Auth_Connection_String_From_Client()
	{
		// Arrange - without it MySQL reads last sign in times in the local time zone, which the MySQL tests
		// can't show where that is UTC, as it is in CI - #795
		var name = Rnd.Str;
		var original = Rnd.Str;
		var expected = Rnd.Str;
		var config = new DbConfig
		{
			Default = name,
			Connections = new() { [name] = new() { ConnectionString = original } }
		};
		var client = Substitute.For<IAuthDbClient>();
		client.GetAuthConnectionString(original).Returns(expected);

		// Act
		var result = new AuthDb(client, Options.Create(config), Substitute.For<ILog<AuthDb>>());

		// Assert
		Assert.Equal(expected, result.Config.ConnectionString);
	}
}
