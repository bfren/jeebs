// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Jeebs.Testing.Databases;

[assembly: AssemblyFixture(typeof(RqliteServer))]

namespace Jeebs.Testing.Databases;

public sealed class RqliteServer : ContainerServer<IContainer>
{
	private const int Port =
		4001;

	protected override IContainer Build() =>
		new ContainerBuilder("rqlite/rqlite:9.3.0")
			.WithPortBinding(Port, true)
			.WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r.ForPort(Port).ForPath("/readyz")))
			.Build();

	public async Task<string> GetAddressAsync()
	{
		var server = await Container;
		return $"http://{server.Hostname}:{server.GetMappedPublicPort(Port)}";
	}
}
