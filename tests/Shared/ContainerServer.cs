// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace Jeebs.Testing.Databases;

/// <summary>
/// One real server in a throwaway container, shared by every test in the assembly. It starts when the first test
/// asks for it, so running only the other tests doesn't wait for it.
/// </summary>
public abstract class ContainerServer<TContainer> : IAsyncDisposable
	where TContainer : IContainer
{
	private readonly Lazy<Task<TContainer>> container;

	protected ContainerServer() =>
		container = new(StartAsync);

	protected Task<TContainer> Container =>
		container.Value;

	protected abstract TContainer Build();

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

	public async ValueTask DisposeAsync()
	{
		if (container.IsValueCreated && container.Value.IsCompletedSuccessfully)
		{
			await (await container.Value).DisposeAsync();
		}

		GC.SuppressFinalize(this);
	}
}
