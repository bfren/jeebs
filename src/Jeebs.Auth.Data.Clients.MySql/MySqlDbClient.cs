// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using Jeebs.Auth.Data.Tables;
using Jeebs.Data.Common;
using Microsoft.Extensions.Logging;
using MySqlConnector;
using SimpleMigrations;
using SimpleMigrations.Console;
using SimpleMigrations.DatabaseProvider;

namespace Jeebs.Auth.Data.Clients.MySql;

/// <inheritdoc cref="IAuthDbClient"/>
public sealed class MySqlDbClient : Jeebs.Data.Clients.MySql.MySqlDbClient, IAuthDbClient
{
	/// <inheritdoc/>
	public MySqlDbClient(IAdapter adapter, ILoggerFactory loggerFactory) : base(adapter, loggerFactory) { }

	/// <inheritdoc/>
	public string GetUpdateUserLastSignInQuery() =>
		$@"
			UPDATE `{AuthDb.Schema}.{AuthUserTable.TableName}`
			SET `{new AuthUserTable().LastSignedIn}` = UTC_TIMESTAMP()
			WHERE `{new AuthUserTable().Id}` = @id;
			SELECT ROW_COUNT();
		";

	/// <inheritdoc/>
	/// <remarks>
	/// Sets <c>DateTimeKind=Utc</c>, because the last sign in is saved as UTC in a column with no time zone.
	/// </remarks>
	/// <param name="connectionString">Connection string.</param>
	/// <returns><paramref name="connectionString"/> with <c>DateTimeKind=Utc</c>.</returns>
	// Not set in GetConnection, as an app's main database can share this client, and MySqlConnector would then
	// refuse any local DateTime the app sends - #795
	public string GetAuthConnectionString(string connectionString) =>
		new MySqlConnectionStringBuilder(connectionString) { DateTimeKind = MySqlDateTimeKind.Utc }.ConnectionString;

	private void DoMigration(string connectionString, Action<SimpleMigrator> act)
	{
		// Connection to database - from the shared data source, so MySqlConnector can log
		using var db = GetConnection(connectionString);

		// Get migration objects
		var provider = new MysqlDatabaseProvider(db) { TableName = $"`{AuthDb.Schema}.version_info`" };
		var migrator = new SimpleMigrator(typeof(MySqlDbClient).Assembly, provider, new ConsoleLogger());

		// Get all the migrations
		migrator.Load();

		// Perform the migration
		act(migrator);
	}

	/// <inheritdoc/>
	public void Nuke(string connectionString) =>
		DoMigration(connectionString, migrator => migrator.MigrateTo(0));

	/// <inheritdoc/>
	public void MigrateToLatest(string connectionString) =>
		DoMigration(connectionString, migrator => migrator.MigrateToLatest());
}
