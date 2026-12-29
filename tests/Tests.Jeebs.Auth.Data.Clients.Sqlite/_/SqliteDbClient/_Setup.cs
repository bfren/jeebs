// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.Db;
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Logging;
using Microsoft.Extensions.Options;

namespace Jeebs.Auth.Data.Clients.Sqlite.SqliteDbClient_Tests;

/// <summary>
/// Uses a real SQLite file, because each query opens its own connection so an in-memory database is always empty.
/// </summary>
public abstract class SqliteDbClient_Setup : IDisposable
{
	private readonly string file =
		Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");

	protected string ConnectionString =>
		$"Data Source={file}";

	protected (SqliteDbClient client, AuthDataProvider auth) Setup()
	{
		var name = Rnd.Str;
		var config = new DbConfig
		{
			Default = name,
			Connections = new() { [name] = new() { ConnectionString = ConnectionString } }
		};

		var client = new SqliteDbClient(DapperAdapter.DefaultInstance);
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

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			File.Delete(file);
		}
	}

	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}
}
