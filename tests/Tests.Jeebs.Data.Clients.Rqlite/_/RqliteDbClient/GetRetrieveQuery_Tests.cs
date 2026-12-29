// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Reflection;
using Jeebs.Data.Map;

namespace Jeebs.Data.Clients.Rqlite.RqliteDbClient_Tests;

public class GetRetrieveQuery_Tests
{
	[Fact]
	public void Returns_Valid_Select_Query()
	{
		// Arrange
		var client = new RqliteDbClient();

		var schema = Rnd.Str;
		var name = Rnd.Str;
		var table = new TableName(schema, name);

		var c0Name = Rnd.Str;
		var c0Alias = Rnd.Str;
		var c0 = new Column(table, c0Name, Helpers.CreateInfoFromAlias(c0Alias));

		var c1Name = Rnd.Str;
		var c1Alias = Rnd.Str;
		var c1 = new Column(table, c1Name, Helpers.CreateInfoFromAlias(c1Alias));

		var c2Name = Rnd.Str;
		var c2Alias = Rnd.Str;
		var c2Property = Substitute.ForPartsOf<PropertyInfo>();
		c2Property.Name.Returns(c2Alias);
		var c2 = new Column(table, c2Name, c2Property);

		var list = new ColumnList([c0, c1]);

		// The schema is left out on purpose: SQLite reads "schema.table" as a table in an attached database, and rqlite
		// doesn't allow attaching one. The SQLite client keeps it as part of the name, for the auth tables - #538, #743
		var expected = "SELECT" +
			$" {c0Name} AS \"{c0Alias}\"," +
			$" {c1Name} AS \"{c1Alias}\"" +
			$" FROM {name}" +
			$" WHERE {c2Name} = :Id LIMIT 1";

		// Act
		var result = client.GetRetrieveQueryTest(table, list, c2);

		// Assert
		Assert.Equal(expected, result);
	}
}
