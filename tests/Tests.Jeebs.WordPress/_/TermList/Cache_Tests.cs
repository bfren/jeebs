// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.Db;
using Jeebs.Data.Common;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Enums;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Jeebs.WordPress.TermList_Tests;

public class Cache_Tests
{
	[Fact]
	public async Task Model_With_TermList__Is_Read_From_Cache_With_Taxonomy()
	{
		// Arrange
		var cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
		var service = new DistributedCacheService(new DbConfig(), cache);
		var query = Rnd.Str;
		var title = Rnd.Str;
		var calls = 0;
		Task<IEnumerable<PostModel>> fetch()
		{
			calls++;
			return Task.FromResult<IEnumerable<PostModel>>([new() { Title = title }]);
		}

		// Act
		_ = await service.GetOrCreateAsync(query, null, fetch, TimeSpan.FromMinutes(1));
		var result = await service.GetOrCreateAsync(query, null, fetch, TimeSpan.FromMinutes(1));

		// Assert
		Assert.Equal(1, calls);
		var post = Assert.Single(result);
		Assert.Equal(title, post.Title);
		Assert.Equal(Taxonomy.PostCategory, post.Categories.Taxonomy);
		Assert.Empty(post.Categories);
	}

	public sealed record class PostModel : WpPostEntityWithId
	{
		public string Title { get; init; } = string.Empty;

		public TermList Categories { get; init; } = new(Taxonomy.PostCategory);
	}
}
