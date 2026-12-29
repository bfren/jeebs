// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data.Common;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace Jeebs.Testing.Databases;

/// <summary>
/// One real database server in a throwaway container, shared by every test in the assembly. It starts when the first
/// test asks for a database, so running only the other tests doesn't wait for it.
/// </summary>
public abstract class DatabaseServer<TContainer> : IAsyncDisposable
	where TContainer : IContainer, IDatabaseContainer
{
	private readonly Lazy<Task<TContainer>> container;

	protected DatabaseServer() =>
		container = new(StartAsync);

	protected abstract TContainer Build();

	protected abstract DbConnection Connect(string connectionString);

	private async Task<TContainer> StartAsync()
	{
		TContainer server;
		try
		{
			server = Build();
		}
		// CI must never skip these tests, so there the exception fails them - #794
		catch (DockerUnavailableException) when (Environment.GetEnvironmentVariable("CI") != "true")
		{
			Assert.Skip("Docker is not available, and this test needs a real database server.");
			throw;
		}

		await server.StartAsync();
		return server;
	}

	/// <summary>
	/// Create an empty database, so tests can't see each other's rows, and return its connection string.
	/// </summary>
	public async Task<string> CreateDatabaseAsync()
	{
		var server = await container.Value;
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

	public async ValueTask DisposeAsync()
	{
		if (container.IsValueCreated && container.Value.IsCompletedSuccessfully)
		{
			await (await container.Value).DisposeAsync();
		}

		GC.SuppressFinalize(this);
	}
}
