// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Map;

namespace Jeebs.Data.Clients.Sqlite.SqliteDbClient_Tests;

public class Escape_Tests : SqliteDbClient_Setup
{
	[Fact]
	public void Table_With_Schema__Returns_Schema_And_Name_As_One_Quoted_Name()
	{
		// Arrange
		var (client, _) = Setup();
		var schema = Rnd.Str;
		var name = Rnd.Str;

		// Act
		var result = client.Escape(new TableName(schema, name));

		// Assert
		Assert.Equal($"\"{schema}.{name}\"", result);
	}

	[Fact]
	public void Table_Without_Schema__Returns_Quoted_Name()
	{
		// Arrange
		var (client, _) = Setup();
		var name = Rnd.Str;

		// Act
		var result = client.Escape(new TableName(name));

		// Assert
		Assert.Equal($"\"{name}\"", result);
	}
}
