// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data.Common;
using Jeebs.Testing.Databases;
using Npgsql;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(PostgreSqlServer))]

namespace Jeebs.Testing.Databases;

public sealed class PostgreSqlServer : DatabaseServer<PostgreSqlContainer>
{
	protected override PostgreSqlContainer Build() =>
		new PostgreSqlBuilder("postgres:18").Build();

	protected override DbConnection Connect(string connectionString) =>
		new NpgsqlConnection(connectionString);
}
