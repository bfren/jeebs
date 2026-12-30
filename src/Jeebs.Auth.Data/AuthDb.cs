// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Tables;
using Jeebs.Config.Db;
using Jeebs.Data.Common;
using Jeebs.Data.Map;
using Jeebs.Logging;
using Microsoft.Extensions.Options;

namespace Jeebs.Auth.Data;

/// <inheritdoc cref="IAuthDb"/>
public sealed class AuthDb : Db, IAuthDb
{
	/// <summary>
	/// Gets the schema name.
	/// </summary>
	public static string Schema { get; } = "auth";

	/// <inheritdoc/>
	public new IAuthDbClient Client { get; private init; }

	/// <inheritdoc/>
	public AuthRoleTable Role { get; }

	/// <inheritdoc/>
	public AuthUserTable User { get; }

	/// <inheritdoc/>
	public AuthUserRoleTable UserRole { get; }

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="client">IAuthDbClient.</param>
	/// <param name="config">DbConfig.</param>
	/// <param name="log">ILog.</param>
	public AuthDb(IAuthDbClient client, IOptions<DbConfig> config, ILog<AuthDb> log) :
		base(client, GetConfig(client, config.Value), log)
	{
		// Set Client
		Client = client;

		// Create tables
		Role = new();
		User = new();
		UserRole = new();

		// Map entities to tables
		_ = Map<AuthRoleEntity>.To(Role);
		_ = Map<AuthUserEntity>.To(User);
		_ = Map<AuthUserRoleEntity>.To(UserRole);

		// Add custom type handlers
		AddTypeHandlers();
	}

	private static DbConnectionConfig GetConfig(IAuthDbClient client, DbConfig config)
	{
		var connection = config.GetAuthenticationConnection().Unwrap();
		return connection with { ConnectionString = client.GetAuthConnectionString(connection.ConnectionString) };
	}

	/// <inheritdoc/>
	public void AddTypeHandlers() =>
		Client.TypeMap(m => m.AddIdTypeHandlers());

	/// <inheritdoc/>
	public void MigrateToLatest() =>
		Client.MigrateToLatest(Config.ConnectionString);
}
