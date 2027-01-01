// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Docker.DotNet;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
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

	// CI must never skip these tests - #794
	private static bool IsCI =>
		Environment.GetEnvironmentVariable("CI") == "true";

	protected abstract TContainer Build();

	private async Task<TContainer> StartAsync()
	{
		TContainer server;
		try
		{
			server = Build();
		}
		catch (DockerUnavailableException) when (!IsCI)
		{
			Assert.Skip("Docker is not available, and this test needs a real database server.");
			throw;
		}

		// Starting the container would download a missing image, which can take many minutes - #821
		if (!IsCI && !await ImageExistsAsync(server.Image.FullName))
		{
			Assert.Skip(
				$"The image {server.Image.FullName} isn't on this machine. " +
				$"To run this test: docker pull {server.Image.FullName}"
			);
		}

		await server.StartAsync();
		return server;
	}

	private static async Task<bool> ImageExistsAsync(string image)
	{
		using var docker = TestcontainersSettings.OS.DockerEndpointAuthConfig.GetDockerClientBuilder().Build();
		try
		{
			_ = await docker.Images.InspectImageAsync(image);
			return true;
		}
		catch (DockerImageNotFoundException)
		{
			return false;
		}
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
