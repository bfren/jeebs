// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Data.SQLite;
using Jeebs.Auth.Data.Tables;
using Jeebs.Data.Common;
using SimpleMigrations;
using SimpleMigrations.Console;
using SimpleMigrations.DatabaseProvider;

namespace Jeebs.Auth.Data.Clients.Sqlite;

/// <inheritdoc cref="IAuthDbClient"/>
public sealed class SqliteDbClient : Jeebs.Data.Clients.Sqlite.SqliteDbClient, IAuthDbClient
{
	/// <inheritdoc/>
	public SqliteDbClient(IAdapter adapter) : base(adapter) { }

	/// <inheritdoc/>
	// the Z marks the time as UTC - without it, it is read back as local time
	public string GetUpdateUserLastSignInQuery() =>
		$@"
			UPDATE ""{AuthDb.Schema}.{AuthUserTable.TableName}""
			SET ""{new AuthUserTable().LastSignedIn}"" = strftime('%Y-%m-%d %H:%M:%SZ', 'now')
			WHERE ""{new AuthUserTable().Id}"" = @id
			RETURNING *;
		";

	private static void DoMigration(string connectionString, Action<SimpleMigrator> act)
	{
		// Connection to database
		using var db = new SQLiteConnection(connectionString);

		// Get migration objects
		var provider = new SqliteDatabaseProvider(db) { TableName = $"\"{AuthDb.Schema}.version_info\"" };
		var migrator = new SimpleMigrator(typeof(SqliteDbClient).Assembly, provider, new ConsoleLogger());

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
