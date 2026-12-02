// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Data.Common;

namespace Jeebs.Data.Common;

/// <summary>
/// Database client.
/// </summary>
public interface IDbClient : Data.IDbClient
{
	/// <summary>
	/// Gets the adapter that executes queries and maps to result types.
	/// </summary>
	IAdapter Adapter { get; }

	/// <summary>
	/// Create a database connection (not yet opened) for the connection string.
	/// </summary>
	/// <param name="connectionString">Database connection string.</param>
	DbConnection GetConnection(string connectionString);

	/// <summary>
	/// Execute actions requiring type mapping.
	/// </summary>
	/// <remarks>
	/// Implementations must be thread-safe as mapping usually uses static classes.
	/// </remarks>
	/// <param name="mapper">ITypeMapper action.</param>
	void TypeMap(Action<ITypeMapper> mapper);
}
