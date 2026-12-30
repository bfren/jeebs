// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Testing.Databases.Repository_Tests;

public class CreateAsync_Tests(DbServer server) : DbClient_Setup(server)
{
	[Fact]
	public async Task Saves_Row__Returns_Its_Id()
	{
		// Arrange
		var (_, books) = await SetupAsync();
		var first = new Book { Title = Rnd.Str, Pages = 1 };
		var second = new Book { Title = Rnd.Str, Pages = 2 };

		// Act
		var firstId = (await books.CreateAsync(first)).Unwrap();
		var secondId = (await books.CreateAsync(second)).Unwrap();

		// Assert
		Assert.NotEqual(firstId, secondId);
		Assert.Equal(first with { Id = firstId }, (await books.RetrieveAsync<Book>(firstId)).Unwrap());
		Assert.Equal(second with { Id = secondId }, (await books.RetrieveAsync<Book>(secondId)).Unwrap());
	}
}
