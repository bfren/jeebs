// Jeebs Test Applications
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Logging;
using Microsoft.Extensions.Hosting;

namespace ServiceApp;

public class App : Jeebs.Apps.ServiceApp<AppService>;

// BackgroundService runs ExecuteAsync after startup, so waiting for input doesn't hold up the host
public class AppService(ILog log) : BackgroundService
{
	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		log.Dbg("Hello, world!");

		while (await Console.In.ReadLineAsync(stoppingToken) is string response)
		{
			log.Dbg("Response: {Response}", response);
		}
	}
}
