// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.Db;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Jeebs.Data.Common.DistributedCacheService_Tests;

public class GetOrCreateAsync_Tests
{
	private static (DistributedCacheService, Func<Task<int>>, Func<int>) Setup()
	{
		var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
		var service = new DistributedCacheService(new DbConfig(), cache);
		var calls = 0;
		return (service, () => Task.FromResult(++calls), () => calls);
	}

	[Theory]
	[InlineData(1)]
	[InlineData(60)]
	[InlineData(3600)]
	public async Task Positive_Expiration__Caches_Result(int seconds)
	{
		// Arrange
		var (service, fetch, calls) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromSeconds(seconds);

		// Act
		var r0 = await service.GetOrCreateAsync(query, null, fetch, expiration);
		var r1 = await service.GetOrCreateAsync(query, null, fetch, expiration);

		// Assert
		Assert.Equal(1, calls());
		Assert.Equal(r0, r1);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(-5)]
	public async Task Zero_Or_Negative_Expiration__Does_Not_Cache(int seconds)
	{
		// Arrange
		var (service, fetch, calls) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromSeconds(seconds);

		// Act
		_ = await service.GetOrCreateAsync(query, null, fetch, expiration);
		_ = await service.GetOrCreateAsync(query, null, fetch, expiration);

		// Assert
		Assert.Equal(2, calls());
	}

	[Fact]
	public async Task Same_Query_Different_Result_Types__Do_Not_Share_Entry()
	{
		// Arrange
		var (service, _, _) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var expected = new ModelB(Rnd.Str, Rnd.Int);

		// Act
		_ = await service.GetOrCreateAsync(query, null, () => Task.FromResult(new ModelA(Rnd.Str)), expiration);
		var result = await service.GetOrCreateAsync(query, null, () => Task.FromResult(expected), expiration);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public async Task Parameters_Cannot_Be_Serialised__Does_Not_Cache()
	{
		// Arrange
		var (service, fetch, calls) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);

		// Act - System.Type can't be serialised
		_ = await service.GetOrCreateAsync(query, new { Value = typeof(int) }, fetch, expiration);
		_ = await service.GetOrCreateAsync(query, new { Value = typeof(string) }, fetch, expiration);

		// Assert
		Assert.Equal(2, calls());
	}

	[Fact]
	public async Task Dates_In_Same_Second__Do_Not_Share_Entry()
	{
		// Arrange
		var (service, fetch, calls) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var date = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

		// Act
		_ = await service.GetOrCreateAsync(query, new { Date = date }, fetch, expiration);
		_ = await service.GetOrCreateAsync(query, new { Date = date.AddTicks(1) }, fetch, expiration);

		// Assert
		Assert.Equal(2, calls());
	}

	public sealed record class ModelA(string Name);

	public sealed record class ModelB(string Name, int Age);
}
