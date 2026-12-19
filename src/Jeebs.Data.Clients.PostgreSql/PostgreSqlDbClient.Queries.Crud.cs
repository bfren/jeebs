// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Data.Clients.PostgreSql;

public partial class PostgreSqlDbClient
{
	/// <inheritdoc/>
	protected override string InsertedIdQuery =>
		"SELECT LASTVAL()";
}
