// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Testing.Databases.Repository_Tests;

public class UpdateAsync_Tests(DbServer server) : DbClient_Setup(server)
{
	[Fact]
	public async Task Saves_Changes__Adds_One_To_Version__Keeps_Other_Rows()
	{
		// Arrange
		var (_, books) = await SetupAsync();
		var id = (await books.CreateAsync(new() { Title = Rnd.Str })).Unwrap();
		var otherId = (await books.CreateAsync(new() { Title = Rnd.Str })).Unwrap();
		var book = (await books.RetrieveAsync<Book>(id)).Unwrap();
		var other = (await books.RetrieveAsync<Book>(otherId)).Unwrap();
		var changed = book with { Title = Rnd.Str, Pages = 3 };

		// Act
		var result = await books.UpdateAsync(changed);

		// Assert
		Assert.True(result.Unwrap());
		Assert.Equal(changed with { Version = book.Version + 1 }, (await books.RetrieveAsync<Book>(id)).Unwrap());
		Assert.Equal(other, (await books.RetrieveAsync<Book>(otherId)).Unwrap());
	}

	[Fact]
	public async Task Old_Version__Returns_False__Keeps_Row()
	{
		// Arrange
		var (_, books) = await SetupAsync();
		var id = (await books.CreateAsync(new() { Title = Rnd.Str })).Unwrap();
		var old = (await books.RetrieveAsync<Book>(id)).Unwrap();
		_ = (await books.UpdateAsync(old with { Title = Rnd.Str })).Unwrap();
		var current = (await books.RetrieveAsync<Book>(id)).Unwrap();

		// Act
		var result = await books.UpdateAsync(old with { Title = Rnd.Str });

		// Assert
		Assert.False(result.Unwrap());
		Assert.Equal(current, (await books.RetrieveAsync<Book>(id)).Unwrap());
	}
}
