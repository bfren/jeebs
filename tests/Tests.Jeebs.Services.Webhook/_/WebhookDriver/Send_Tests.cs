// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Concurrent;
using System.Net;
using Jeebs.Apps;
using Jeebs.Config;
using Jeebs.Config.Services.Slack;
using Jeebs.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Jeebs.Services.Webhook.WebhookDriver_Tests;

public class Send_Tests
{
	private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

	[Fact]
	public async Task Sends_Message__Does_Not_Log_Address()
	{
		// Arrange
		var name = Rnd.Str;
		var secret = Guid.NewGuid().ToString("N");
		var address = $"https://localhost/services/{secret}";
		var config = new JeebsConfig
		{
			Services = new() { Slack = new() { [name] = new SlackConfig { Webhook = address } } }
		};

		// Failed requests are logged by the driver after HttpClient has finished logging, so wait for that
		var finished = new TaskCompletionSource();
		var log = Substitute.For<ILog>();
		log.When(x => x.Wrn(Arg.Any<string>(), Arg.Any<object[]>())).Do(_ => finished.SetResult());

		using var handler = new TestHandler();
		using var logs = new TestLoggerProvider();
		var services = new ServiceCollection();
		_ = services.AddLogging(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(logs));
		new App().ConfigureServices(
			new(new Dictionary<object, object>()) { Configuration = new ConfigurationBuilder().Build() },
			services
		);
		_ = services.ConfigureHttpClientDefaults(b => b.ConfigurePrimaryHttpMessageHandler(() => handler));
		await using var provider = services.BuildServiceProvider();
		var factory = provider.GetRequiredService<IHttpClientFactory>();
		var driver = new TestDriver(name, new(factory, log, Options.Create(config)));

		// Act
		driver.Send(Rnd.Str);
		await finished.Task.WaitAsync(Timeout, TestContext.Current.CancellationToken);

		// Assert
		Assert.Equal(address, handler.Address);
		Assert.DoesNotContain(logs.Text, x => x.Contains(secret, StringComparison.Ordinal));
	}

	public sealed class TestArgs(IHttpClientFactory factory, ILog log, IOptions<JeebsConfig> config) :
		WebhookDriverArgs<SlackConfig>(factory, log, config, c => c.Slack);

	public sealed class TestDriver(string name, TestArgs args) : WebhookDriver<SlackConfig, string>(name, args)
	{
		public override void Send(IWebhookMessage message) =>
			Send(new HttpRequestMessage(HttpMethod.Post, ServiceConfig.Webhook));
	}

	private sealed class TestHandler : HttpMessageHandler
	{
		public string? Address { get; private set; }

		protected override Task<HttpResponseMessage> SendAsync(
			HttpRequestMessage request,
			CancellationToken cancellationToken
		)
		{
			Address = request.RequestUri?.AbsoluteUri;
			return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
		}
	}

	/// <summary>
	/// Keeps the text of every log entry and scope, from every category.
	/// </summary>
	private sealed class TestLoggerProvider : ILoggerProvider, ILogger
	{
		public ConcurrentQueue<string> Text { get; } = [];

		public ILogger CreateLogger(string categoryName) =>
			this;

		public IDisposable? BeginScope<TState>(TState state) where TState : notnull
		{
			Text.Enqueue($"{state}");
			return null;
		}

		public bool IsEnabled(LogLevel logLevel) =>
			true;

		public void Log<TState>(
			LogLevel logLevel,
			EventId eventId,
			TState state,
			Exception? exception,
			Func<TState, Exception?, string> formatter
		) =>
			Text.Enqueue(formatter(state, exception));

		public void Dispose() { }
	}
}
