// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Dapper;
using Jeebs.Auth.Data.Clients.MySql.MySqlDbClient_Tests;
using Jeebs.Testing.Databases;
using MySqlConnector;
using SimpleMigrations;
using SimpleMigrations.DatabaseProvider;

namespace Jeebs.Auth.Data.Clients.MySql.Migrations.ConvertLastSignedInToUtc_Tests;

public class Migrate_Tests(MySqlServer server) : MySqlDbClient_Setup(server)
{
	private static readonly DateTime ServerTime =
		new(2026, 7, 1, 22, 30, 15);

	private static readonly DateTime UtcTime =
		ServerTime - MySqlServer.UtcOffset;

	/// <summary>
	/// Migrate to <paramref name="from"/>, save a user who has signed in and one who hasn't, then migrate to
	/// <paramref name="to"/> and return their last sign-in times.
	/// </summary>
	private async Task<DateTime?[]> MigrateAsync(long from, long to, DateTime signedIn)
	{
		_ = await SetupAsync();
		await using var connection = new MySqlConnection(ConnectionString);
		await connection.OpenAsync(TestContext.Current.CancellationToken);
		var provider = new MysqlDatabaseProvider(connection) { TableName = "`auth.version_info`" };
		var migrator = new SimpleMigrator(typeof(MySqlDbClient).Assembly, provider);
		migrator.Load();
		migrator.MigrateTo(from);
		_ = await connection.ExecuteAsync(
			"INSERT INTO `auth.user` (user_email, user_password_hash, user_last_signed_in) " +
			"VALUES ('a', '', @signedIn), ('b', '', NULL)",
			new { signedIn }
		);

		migrator.MigrateTo(to);

		return
		[
			.. await connection.QueryAsync<DateTime?>(
				"SELECT user_last_signed_in FROM `auth.user` ORDER BY user_email"
			)
		];
	}

	[Fact]
	public async Task Up__Converts_Server_Time_To_Utc()
	{
		// Arrange

		// Act
		var result = await MigrateAsync(7, 8, ServerTime);

		// Assert
		Assert.Equal([UtcTime, null], result);
	}

	[Fact]
	public async Task Down__Converts_Utc_To_Server_Time()
	{
		// Arrange

		// Act
		var result = await MigrateAsync(8, 7, UtcTime);

		// Assert
		Assert.Equal([ServerTime, null], result);
	}
}
