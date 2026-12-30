// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Testing.Databases.Repository_Tests;

public class RetrieveAsync_Tests(DbServer server) : DbClient_Setup(server)
{
	[Fact]
	public async Task No_Row_With_Id__Returns_Failure()
	{
		// Arrange
		var (_, books) = await SetupAsync();
		var id = (await books.CreateAsync(new() { Title = Rnd.Str })).Unwrap();

		// Act
		var result = await books.RetrieveAsync<Book>(BookId.Wrap(id.Value + 1));

		// Assert
		_ = result.AssertFailure();
	}
}
