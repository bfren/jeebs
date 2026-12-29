// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data;
using System.Data.Common;

namespace Jeebs.Data.Adapters.Dapper.DapperAdapter_Tests;

public class ExecuteAsync_Tests
{
	[Fact]
	public async Task Returns_Null__Failure_Does_Not_Include_Query()
	{
		// Arrange
		// a failure without an exception can be shown to visitors, who must not see the query
		var query = Rnd.Guid.ToString();
		var command = Substitute.For<DbCommand>();
		_ = command.ExecuteScalarAsync(Arg.Any<CancellationToken>())
			.Returns((object?)null);
		var connection = Substitute.For<IDbConnection>();
		_ = connection.State.Returns(ConnectionState.Open);
		_ = connection.CreateCommand().Returns(command);
		var adapter = new DapperAdapter();

		// Act
		var result = await adapter.ExecuteAsync<string>(connection, Substitute.For<DbTransaction>(), query, null, CommandType.Text);

		// Assert
		var failure = result.AssertFailure();
		Assert.Null(failure.Exception);
		Assert.DoesNotContain(query, F.Format(failure.Message, failure.Args), StringComparison.Ordinal);
	}
}
