// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using Microsoft.Extensions.Options;

namespace Jeebs.Config.Db;

/// <summary>
/// Database configuration.
/// </summary>
public sealed partial record class DbConfig : IOptions<DbConfig>
{
	/// <summary>
	/// Path to database settings configuration section.
	/// </summary>
	public static readonly string Key = JeebsConfig.Key + ":db";

	/// <summary>
	/// Gets the default database connection name.
	/// </summary>
	public string Default { get; init; } = string.Empty;

	/// <summary>
	/// Authentication database connection name.
	/// </summary>
	public string Authentication
	{
		get =>
			field ?? Default;

		init;
	}

	/// <summary>
	/// Gets the time in seconds to cache database query results. Set to 0 (or less) to disable caching.
	/// </summary>
	public int QueryCacheSeconds { get; init; }

	/// <summary>
	/// Gets the dictionary of database connections.
	/// </summary>
	public Dictionary<string, DbConnectionConfig> Connections { get; init; } = [];

	/// <inheritdoc/>
	DbConfig IOptions<DbConfig>.Value =>
		this;

	/// <summary>
	/// Retrieve default Connection.
	/// </summary>
	public Result<DbConnectionConfig> GetConnection() =>
		GetConnection(Default);

	/// <summary>
	/// Retrieve Connection by name.
	/// </summary>
	/// <param name="name">Connection name.</param>
	public Result<DbConnectionConfig> GetConnection(string name)
	{
		// Name cannot be null or empty
		var nameOrDefault = string.IsNullOrWhiteSpace(name) ? Default : name;
		if (string.IsNullOrWhiteSpace(nameOrDefault))
		{
			return DefaultConnectionNameNotSpecified();
		}

		// The list of defined connections cannot be empty
		if (Connections.Count == 0)
		{
			return NoConnectionsDefined();
		}

		// Attempt to retrieve the connection
		if (Connections.TryGetValue(nameOrDefault, out var config))
		{
			return config;
		}

		return ConnectionNotFound(nameOrDefault);
	}

	/// <summary>
	/// Retrieve the authentication database Connection defined by <see cref="Authentication"/>.
	/// </summary>
	/// <returns>The Authentication Connection configuration.</returns>
	public Result<DbConnectionConfig> GetAuthenticationConnection() =>
		GetConnection(Authentication);

	[Failure("You must specify the name of the default database connection.")]
	private static partial Failure DefaultConnectionNameNotSpecified();

	[Failure("At least one database connection must be defined.")]
	private static partial Failure NoConnectionsDefined();

	[Failure("A connection named '{Name}' could not be found.")]
	private static partial Failure ConnectionNotFound(string name);
}
