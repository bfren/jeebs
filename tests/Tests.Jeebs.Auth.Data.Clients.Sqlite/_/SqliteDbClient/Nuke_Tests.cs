// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Auth.Data.Clients.Sqlite.SqliteDbClient_Tests;

public class Nuke_Tests : SqliteDbClient_Setup
{
	[Fact]
	public async Task Removes_Tables__Migrating_Again_Creates_Them_Empty()
	{
		// Arrange
		var (client, auth) = Setup();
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
