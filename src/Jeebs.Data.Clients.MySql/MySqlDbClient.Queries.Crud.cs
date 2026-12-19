// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Data.Clients.MySql;

public partial class MySqlDbClient
{
	/// <inheritdoc/>
	protected override string InsertedIdQuery =>
		"SELECT LAST_INSERT_ID()";
}
