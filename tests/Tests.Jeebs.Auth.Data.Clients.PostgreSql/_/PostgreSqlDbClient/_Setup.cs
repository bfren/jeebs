// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.Db;
using Jeebs.Logging;
using Jeebs.Testing.Databases;
using Microsoft.Extensions.Options;

namespace Jeebs.Auth.Data.Clients.PostgreSql.PostgreSqlDbClient_Tests;

/// <summary>
/// Uses a real server, because comparing the SQL text can't show whether the database accepts it - #794.
/// </summary>
public abstract class PostgreSqlDbClient_Setup(PostgreSqlServer server)
{
	protected string ConnectionString { get; private set; } = string.Empty;

	protected async Task<(PostgreSqlDbClient client, AuthDataProvider auth)> SetupAsync()
	{
		ConnectionString = await server.CreateDatabaseAsync();

		var name = Rnd.Str;
		var config = new DbConfig
		{
			Default = name,
			Connections = new() { [name] = new() { ConnectionString = ConnectionString } }
		};

		var client = new PostgreSqlDbClient();
		var db = new AuthDb(client, Options.Create(config), Substitute.For<ILog<AuthDb>>());
		db.MigrateToLatest();

		var auth = new AuthDataProvider(
			db,
			new AuthUserRepository(db, Substitute.For<ILog<AuthUserRepository>>()),
			new AuthRoleRepository(db, Substitute.For<ILog<AuthRoleRepository>>()),
			new AuthUserRoleRepository(db, Substitute.For<ILog<AuthUserRoleRepository>>())
		);

		return (client, auth);
	}
}
