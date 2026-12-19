// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Data.Clients.Sqlite;

public partial class SqliteDbClient
{
	/// <inheritdoc/>
	protected override string InsertedIdQuery =>
		"SELECT last_insert_rowid()";
}
