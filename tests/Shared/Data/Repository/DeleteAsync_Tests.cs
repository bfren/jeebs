// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Testing.Databases.Repository_Tests;

public class DeleteAsync_Tests(DbServer server) : DbClient_Setup(server)
{
	[Fact]
	public async Task Deletes_Row__Keeps_Other_Rows()
	{
		// Arrange
		var (_, books) = await SetupAsync();
		var id = (await books.CreateAsync(new() { Title = Rnd.Str })).Unwrap();
		var otherId = (await books.CreateAsync(new() { Title = Rnd.Str })).Unwrap();
		var book = (await books.RetrieveAsync<Book>(id)).Unwrap();

		// Act
		var result = await books.DeleteAsync(book);

		// Assert
		Assert.True(result.Unwrap());
		_ = (await books.RetrieveAsync<Book>(id)).AssertFailure();
		_ = (await books.RetrieveAsync<Book>(otherId)).Unwrap();
	}

	[Fact]
	public async Task Old_Version__Returns_False__Keeps_Row()
	{
		// Arrange
		var (_, books) = await SetupAsync();
		var id = (await books.CreateAsync(new() { Title = Rnd.Str })).Unwrap();
		var old = (await books.RetrieveAsync<Book>(id)).Unwrap();
		_ = (await books.UpdateAsync(old with { Title = Rnd.Str })).Unwrap();

		// Act
		var result = await books.DeleteAsync(old);

		// Assert
		Assert.False(result.Unwrap());
		_ = (await books.RetrieveAsync<Book>(id)).Unwrap();
	}
}
