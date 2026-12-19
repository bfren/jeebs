// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Data.Clients.SqlServer;

public partial class SqlServerDbClient
{
	/// <inheritdoc/>
	protected override string InsertedIdQuery =>
		"SELECT SCOPE_IDENTITY()";
}
