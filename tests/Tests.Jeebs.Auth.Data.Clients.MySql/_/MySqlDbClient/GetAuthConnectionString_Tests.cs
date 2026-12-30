// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Adapters.Dapper;
using Microsoft.Extensions.Logging.Abstractions;
using MySqlConnector;

namespace Jeebs.Auth.Data.Clients.MySql.MySqlDbClient_Tests;

public class GetAuthConnectionString_Tests
{
	[Fact]
	public void Reads_Dates_As_Utc__Keeps_Other_Settings()
	{
		// Arrange - the last sign in test can't show this where the local time zone is UTC, as it is in CI - #795
		var client = new MySqlDbClient(DapperAdapter.DefaultInstance, NullLoggerFactory.Instance);
		var original = new MySqlConnectionStringBuilder { Server = Rnd.Str, Database = Rnd.Str, Password = Rnd.Str };

		// Act
		var result = client.GetAuthConnectionString(original.ConnectionString);

		// Assert
		original.DateTimeKind = MySqlDateTimeKind.Utc;
		Assert.Equal(original.ConnectionString, result);
	}
}
