// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Text.Json.Serialization;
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

	[Fact]
	public async Task List_Without_Parameterless_Constructor__Is_Read_From_Cache()
	{
		// Arrange
		var (service, _, _) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var value = Rnd.Str;
		var cached = new ModelWithLists();
		cached.Named.Add(value);

		// Act
		_ = await service.GetOrCreateAsync(query, null, () => Task.FromResult(cached), expiration);
		var result = await service.GetOrCreateAsync(query, null, () => Task.FromResult(new ModelWithLists()), expiration);

		// Assert
		Assert.NotSame(cached, result);
		Assert.Equal(ModelWithLists.ListName, result.Named.Name);
		Assert.Equal(value, Assert.Single(result.Named));
	}

	[Fact]
	public async Task Property_With_Default_Value__Is_Replaced_By_Cached_Value()
	{
		// Arrange
		var (service, _, _) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var cached = new ModelWithLists { Plain = ["a", "b"], Shared = new() { Value = Rnd.Str } };

		// Act
		_ = await service.GetOrCreateAsync(query, null, () => Task.FromResult(cached), expiration);
		var result = await service.GetOrCreateAsync(query, null, () => Task.FromResult(new ModelWithLists()), expiration);

		// Assert - populating every property would add to the default list and change the shared default object
		Assert.Equal(["a", "b"], result.Plain);
		Assert.Equal(cached.Shared.Value, result.Shared.Value);
		Assert.Equal(string.Empty, SharedDefault.Instance.Value);
	}

	[Fact]
	public async Task List_Without_Parameterless_Constructor_Has_Default_Items__Fetches_Again()
	{
		// Arrange
		var (service, _, _) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var fresh = new ModelWithDefaultItems { Named = new(Rnd.Str) { "b" } };

		// Act
		_ = await service.GetOrCreateAsync(query, null, () => Task.FromResult(fresh), expiration);
		var result = await service.GetOrCreateAsync(query, null, () => Task.FromResult(fresh), expiration);

		// Assert - reading the cached value would add its items to the default ones
		Assert.Same(fresh, result);
	}

	[Theory]
	[InlineData(DateTimeKind.Unspecified)]
	[InlineData(DateTimeKind.Utc)]
	public async Task Cached_Date__Is_Not_Changed(DateTimeKind kind)
	{
		// Arrange
		var (service, _, _) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var date = new DateTime(2026, 7, 1, 10, 0, 0, kind).AddTicks(1);

		// Act
		_ = await service.GetOrCreateAsync(query, null, () => Task.FromResult(date), expiration);
		var result = await service.GetOrCreateAsync(query, null, () => Task.FromResult(DateTime.MinValue), expiration);

		// Assert
		Assert.Equal(date, result);
		Assert.Equal(kind, result.Kind);
	}

	[Fact]
	public async Task Parameter_With_JsonIgnore__Does_Not_Share_Entry()
	{
		// Arrange
		var (service, fetch, calls) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);

		// Act
		_ = await service.GetOrCreateAsync(query, new ModelWithIgnored { Always = "a" }, fetch, expiration);
		_ = await service.GetOrCreateAsync(query, new ModelWithIgnored { Always = "b" }, fetch, expiration);

		// Assert
		Assert.Equal(2, calls());
	}

	[Fact]
	public async Task Properties_With_JsonIgnore__Are_Read_From_Cache()
	{
		// Arrange - a missing value would be read as the property's default, with no error (#791)
		var (service, _, _) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var cached = new ModelWithIgnored { Always = Rnd.Str, WhenDefault = 0 };
		cached.List.Add(Rnd.Str);

		// Act
		_ = await service.GetOrCreateAsync(query, null, () => Task.FromResult(cached), expiration);
		var result = await service.GetOrCreateAsync(query, null, () => Task.FromResult(new ModelWithIgnored()), expiration);

		// Assert
		Assert.NotSame(cached, result);
		Assert.Equal(cached.Always, result.Always);
		Assert.Equal(0, result.WhenDefault);
		Assert.Equal(cached.List, result.List);
	}

	[Fact]
	public async Task Constructor_Parameter_With_JsonIgnore__Is_Read_From_Cache()
	{
		// Arrange
		var (service, _, _) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var cached = new ModelWithIgnoredParameter(Rnd.Str, Rnd.Str);

		// Act
		_ = await service.GetOrCreateAsync(query, null, () => Task.FromResult(cached), expiration);
		var result = await service.GetOrCreateAsync(
			query, null, () => Task.FromResult(new ModelWithIgnoredParameter("", "")), expiration
		);

		// Assert
		Assert.NotSame(cached, result);
		Assert.Equal(cached, result);
	}

	[Fact]
	public async Task Constructor_Parameter_With_JsonIgnore_And_Other_Name__Is_Read_From_Cache()
	{
		// Arrange
		var (service, _, _) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var cached = new ModelWithRenamedParameter(Rnd.Str);

		// Act
		_ = await service.GetOrCreateAsync(query, null, () => Task.FromResult(cached), expiration);
		var result = await service.GetOrCreateAsync(
			query, null, () => Task.FromResult(new ModelWithRenamedParameter("")), expiration
		);

		// Assert
		Assert.NotSame(cached, result);
		Assert.Equal(cached, result);
	}

	[Fact]
	public async Task Property_With_JsonIgnore_And_Populate__Is_Read_From_Cache()
	{
		// Arrange - without the Populate setting, the list would be read as empty, with no error
		var (service, _, _) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var cached = new ModelWithPopulatedList();
		cached.Items.Add(Rnd.Str);

		// Act
		_ = await service.GetOrCreateAsync(query, null, () => Task.FromResult(cached), expiration);
		var result = await service.GetOrCreateAsync(
			query, null, () => Task.FromResult(new ModelWithPopulatedList()), expiration
		);

		// Assert
		Assert.NotSame(cached, result);
		Assert.Equal(cached.Items, result.Items);
	}

	[Fact]
	public async Task Property_With_JsonIgnore_Cannot_Be_Serialised__Fetches_Again()
	{
		// Arrange - the property refers back to its own object
		var (service, _, _) = Setup();
		var query = Rnd.Str;
		var expiration = TimeSpan.FromMinutes(1);
		var fresh = new ModelWithCycle();

		// Act
		_ = await service.GetOrCreateAsync(query, null, () => Task.FromResult(new ModelWithCycle()), expiration);
		var result = await service.GetOrCreateAsync(query, null, () => Task.FromResult(fresh), expiration);

		// Assert
		Assert.Same(fresh, result);
	}

	public sealed record class ModelWithIgnored
	{
		[JsonIgnore]
		public string Always { get; init; } = string.Empty;

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
		public int WhenDefault { get; init; } = 5;

		[JsonIgnore]
		public NamedList List { get; init; } = new("default");
	}

	public sealed record class ModelWithIgnoredParameter(string Name, [property: JsonIgnore] string Ignored);

	public sealed record class ModelWithRenamedParameter(
		[property: JsonIgnore, JsonPropertyName("other_name")] string Renamed
	);

	public sealed class ModelWithPopulatedList
	{
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		[JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
		public List<string> Items { get; } = [];
	}

	public sealed class ModelWithCycle
	{
		[JsonIgnore]
		public ModelWithCycle Self =>
			this;
	}

	public sealed record class ModelWithDefaultItems
	{
		public NamedList Named { get; init; } = new("default") { "a" };
	}

	public sealed class NamedList(string name) : List<string>
	{
		public string Name { get; } = name;
	}

	public sealed class SharedDefault
	{
		public static readonly SharedDefault Instance = new();

		public string Value { get; set; } = string.Empty;
	}

	public sealed record class ModelWithLists
	{
		public const string ListName = "default";

		public NamedList Named { get; init; } = new(ListName);

		public List<string> Plain { get; init; } = ["a"];

		public SharedDefault Shared { get; init; } = SharedDefault.Instance;
	}

	public sealed record class ModelA(string Name);

	public sealed record class ModelB(string Name, int Age);
}
