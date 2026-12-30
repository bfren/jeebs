// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data.Common;
using Jeebs.Testing.Databases;
using MySqlConnector;
using Testcontainers.MySql;

[assembly: AssemblyFixture(typeof(MySqlServer))]

namespace Jeebs.Testing.Databases;

public sealed class MySqlServer : DatabaseServer<MySqlContainer>
{
	/// <summary>
	/// The server's time zone, which isn't UTC so tests can tell its local time from UTC - #795.
	/// </summary>
	public static readonly TimeSpan UtcOffset =
		TimeSpan.FromHours(-5);

	// root, because each test creates its own database
	protected override MySqlContainer Build() =>
		new MySqlBuilder("mysql:26.10").WithUsername("root").WithCommand("--default-time-zone=-05:00").Build();

	protected override DbConnection Connect(string connectionString) =>
		new MySqlConnection(connectionString);
}
