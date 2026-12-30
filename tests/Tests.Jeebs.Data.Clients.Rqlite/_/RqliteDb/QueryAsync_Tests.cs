// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Jeebs.Config.Db;
using Jeebs.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rqlite.Client;

namespace Jeebs.Data.Clients.Rqlite.RqliteDb_Tests;

/// <summary>
/// Uses the real rqlite client with a fixed response, because that client reads the rows - #803.
/// </summary>
public class QueryAsync_Tests
{
	private const string Row =
		"""{"id":1,"name":"Fred"}""";

	private static RqliteDb Setup()
	{
		var name = Rnd.Str;
		var services = new ServiceCollection();
		_ = services.AddLogging();
		_ = services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
			.AddInMemoryCollection([new($"Rqlite:Clients:{name}:BaseAddress", "http://localhost:4001")])
			.Build()
		);
		_ = services.AddRqlite();
		_ = services.AddHttpClient(name).ConfigurePrimaryHttpMessageHandler(() => new RowHandler());

		var factory = services.BuildServiceProvider().GetRequiredService<IRqliteClientFactory>();
		var config = new DbConfig { Connections = new() { [name] = new() { ConnectionString = name } } };

		return Substitute.ForPartsOf<RqliteDb>(factory, new RqliteDbClient(), config, Substitute.For<ILog>(), name);
	}

	private static async Task AssertWholeRow<T>()
	{
		// Arrange
		var db = Setup();

		// Act
		var result = await db.QueryAsync<T>(Rnd.Str, null);

		// Assert
		Assert.Equal(Row, JsonSerializer.Serialize(Assert.Single(result.Unwrap())));
	}

	[Fact]
	public Task Object__Returns_Whole_Row() =>
		AssertWholeRow<object>();

	[Fact]
	public Task JsonElement__Returns_Whole_Row() =>
		AssertWholeRow<JsonElement>();

	[Fact]
	public Task JsonDocument__Returns_Whole_Row() =>
		AssertWholeRow<JsonDocument>();

	[Fact]
	public Task JsonNode__Returns_Whole_Row() =>
		AssertWholeRow<JsonNode>();

	[Fact]
	public Task JsonObject__Returns_Whole_Row() =>
		AssertWholeRow<JsonObject>();

	[Fact]
	public async Task Type_Cannot_Be_Read_From_Json__Returns_Failure()
	{
		// Arrange
		var db = Setup();

		// Act
		var result = await db.QueryAsync<SameNames>(Rnd.Str, null);

		// Assert
		_ = result.AssertFailure();
	}

	/// <summary>
	/// Can't be read, because both properties have the same JSON name.
	/// </summary>
	public sealed record class SameNames
	{
		[JsonPropertyName("id")]
		public int First { get; init; }

		[JsonPropertyName("id")]
		public int Second { get; init; }
	}

	private sealed class RowHandler : HttpMessageHandler
	{
		protected override Task<HttpResponseMessage> SendAsync(
			HttpRequestMessage request, CancellationToken cancellationToken
		) =>
			Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent($$"""{"results":[{"types":{},"rows":[{{Row}}]}]}""")
			});
	}
}
