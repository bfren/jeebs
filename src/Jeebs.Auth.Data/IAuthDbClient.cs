// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Common;

namespace Jeebs.Auth.Data;

/// <summary>
/// Adds additional Authentication functionality to the base <see cref="IDbClient"/>.
/// </summary>
public interface IAuthDbClient : IDbClient
{
	/// <summary>
	/// Return a query that updates a user's last sign in.
	/// </summary>
	/// <returns>Query text.</returns>
	string GetUpdateUserLastSignInQuery();

	/// <summary>
	/// Add any settings that reading the Authentication tables needs to a connection string. Only
	/// <see cref="AuthDb"/> uses the result, so other databases that share this client are not affected.
	/// </summary>
	/// <param name="connectionString">Connection string.</param>
	/// <returns>The connection string to use - by default <paramref name="connectionString"/>, unchanged.</returns>
	string GetAuthConnectionString(string connectionString) =>
		connectionString;

	/// <summary>
	/// Nuke database (i.e. migrate to 0).
	/// </summary>
	/// <param name="connectionString">Connection string.</param>
	void Nuke(string connectionString);

	/// <summary>
	/// Migrate to the latest version of the Authentication database.
	/// </summary>
	/// <param name="connectionString">Connection string.</param>
	void MigrateToLatest(string connectionString);
}
