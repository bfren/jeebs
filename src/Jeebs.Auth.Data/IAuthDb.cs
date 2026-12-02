// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Tables;
using Jeebs.Data.Common;

namespace Jeebs.Auth.Data;

/// <summary>
/// Adds additional Auth functionality to the base <see cref="IDb"/>.
/// </summary>
public interface IAuthDb : IDb
{
	/// <summary>
	/// Gets the auth database client.
	/// </summary>
	new IAuthDbClient Client { get; }

	/// <summary>
	/// Gets the role table.
	/// </summary>
	AuthRoleTable Role { get; }

	/// <summary>
	/// Gets the user table.
	/// </summary>
	AuthUserTable User { get; }

	/// <summary>
	/// Gets the user role table.
	/// </summary>
	AuthUserRoleTable UserRole { get; }

	/// <summary>
	/// Add any custom type handlers.
	/// </summary>
	void AddTypeHandlers();

	/// <summary>
	/// Migrate to the latest version of the Auth database.
	/// </summary>
	void MigrateToLatest();
}
