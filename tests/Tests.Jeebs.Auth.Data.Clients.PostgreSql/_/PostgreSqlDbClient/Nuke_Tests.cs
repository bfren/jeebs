// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Testing.Databases;

namespace Jeebs.Auth.Data.Clients.PostgreSql.PostgreSqlDbClient_Tests;

public class Nuke_Tests(PostgreSqlServer server) : PostgreSqlDbClient_Setup(server)
{
	[Fact]
	public async Task Runs_Every_Down_Migration__Leaves_Only_Version_Table()
	{
		// Arrange
		var (client, auth) = await SetupAsync();

		// Act
		client.Nuke(ConnectionString);

		// Assert
		var left = await auth.Db.QueryAsync<string>(
			"SELECT table_name AS name FROM information_schema.tables WHERE table_schema = 'auth' " +
			"UNION ALL SELECT routine_name AS name FROM information_schema.routines WHERE routine_schema = 'auth'",
			null
		);
		Assert.Equal("version_info", Assert.Single(left.Unwrap()));
	}

	[Fact]
	public async Task Removes_Tables__Migrating_Again_Creates_Them_Empty()
	{
		// Arrange
		var (client, auth) = await SetupAsync();
		var email = $"{Rnd.Str}@example.com";
		var password = Rnd.Str;
		_ = (await auth.User.CreateAsync(email, password)).Unwrap();

		// Act
		client.Nuke(ConnectionString);
		var withoutTables = await auth.User.CreateAsync(email, password);
		client.MigrateToLatest(ConnectionString);
		var withTables = await auth.User.CreateAsync(email, password);

		// Assert
		_ = withoutTables.AssertFailure();
		_ = withTables.AssertOk();
	}
}
