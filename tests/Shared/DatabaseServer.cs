// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data.Common;
using DotNet.Testcontainers.Containers;

namespace Jeebs.Testing.Databases;

/// <summary>
/// A server that gives each test its own database.
/// </summary>
public abstract class DatabaseServer<TContainer> : ContainerServer<TContainer>
	where TContainer : IContainer, IDatabaseContainer
{
	protected abstract DbConnection Connect(string connectionString);

	/// <summary>
	/// Create an empty database, so tests can't see each other's rows, and return its connection string.
	/// </summary>
	public async Task<string> CreateDatabaseAsync()
	{
		var server = await Container;
		var name = $"test_{Guid.NewGuid():N}";

		await using var connection = Connect(server.GetConnectionString());
		await connection.OpenAsync();
		await using var command = connection.CreateCommand();
		command.CommandText = $"CREATE DATABASE {name}";
		_ = await command.ExecuteNonQueryAsync();

		var builder = new DbConnectionStringBuilder { ConnectionString = server.GetConnectionString() };
		builder["Database"] = name;
		return builder.ConnectionString;
	}
}
