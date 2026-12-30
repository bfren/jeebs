// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data.Common;
using Jeebs.Testing.Databases;
using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;

[assembly: AssemblyFixture(typeof(MsSqlServer))]

namespace Jeebs.Testing.Databases;

public sealed class MsSqlServer : DatabaseServer<MsSqlContainer>
{
	protected override MsSqlContainer Build() =>
		new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest").Build();

	protected override DbConnection Connect(string connectionString) =>
		new SqlConnection(connectionString);
}
