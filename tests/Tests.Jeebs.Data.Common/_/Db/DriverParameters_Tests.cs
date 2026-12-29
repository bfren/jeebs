// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data;
using Jeebs.Data.Query;

namespace Jeebs.Data.Common.Db_Tests;

/// <summary>
/// The adapter must be given plain values, as a driver can't read <see cref="Maybe{T}"/> (#784).
/// </summary>
public class DriverParameters_Tests : Db_Setup
{
	private static readonly QueryParametersDictionary Param =
		new() { { "Name", "value" }, { "Missing", M.None } };

	private static object? IsPlain() =>
		Arg.Is<object?>(x =>
			x is Dictionary<string, object?>
			&& Equals(((Dictionary<string, object?>)x)["Name"], "value")
			&& ((Dictionary<string, object?>)x)["Missing"] == null
		);

	[Fact]
	public async Task ExecuteAsync__Sends_Plain_Values()
	{
		// Arrange
		var (db, v) = Setup();
		var query = Rnd.Str;

		// Act
		await db.ExecuteAsync(query, Param);

		// Assert
		await v.Client.Adapter.Received(1)
			.ExecuteAsync(v.Connection, v.Transaction, query, IsPlain(), CommandType.Text);
	}

	[Fact]
	public async Task InsertAsync__Sends_Plain_Values()
	{
		// Arrange
		var (db, v) = Setup();
		var query = Rnd.Str;

		// Act
		await db.InsertAsync<int>(query, Param);

		// Assert
		await v.Client.Adapter.Received(1)
			.ExecuteAsync<int>(v.Connection, v.Transaction, query, IsPlain(), CommandType.Text);
	}

	[Fact]
	public async Task QueryAsync__Sends_Plain_Values()
	{
		// Arrange
		var (db, v) = Setup();
		var query = Rnd.Str;

		// Act
		await db.QueryAsync<int>(query, Param);

		// Assert
		await v.Client.Adapter.Received(1)
			.QueryAsync<int>(v.Connection, Arg.Any<IDbTransaction?>(), query, IsPlain(), CommandType.Text);
	}

	[Fact]
	public async Task QuerySingleAsync__Sends_Plain_Values()
	{
		// Arrange
		var (db, v) = Setup();
		var query = Rnd.Str;

		// Act
		await db.QuerySingleAsync<int>(query, Param);

		// Assert
		await v.Client.Adapter.Received(1)
			.QuerySingleAsync<int>(v.Connection, Arg.Any<IDbTransaction?>(), query, IsPlain(), CommandType.Text);
	}
}
