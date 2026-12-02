// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Microsoft.Extensions.Options;

namespace Jeebs.Config.WordPress;

/// <summary>
/// WordPress configuration.
/// </summary>
public record class WpConfig : IOptions<WpConfig>
{
	/// <summary>
	/// Path to WordPress settings configuration section.
	/// </summary>
	public static readonly string Key = JeebsConfig.Key + ":wp";

	/// <summary>
	/// Gets the database connection name (accessed via main Jeebs DB settings section).
	/// If empty, will attempt to use the default connection (as defined in main Jeebs DB settings section).
	/// </summary>
	public string Db { get; init; } = string.Empty;

	/// <summary>
	/// Gets the table prefix that overrides the one in the DB connection settings.
	/// </summary>
	public string TablePrefix { get; init; } = string.Empty;

	/// <summary>
	/// Gets the /wp-content/uploads URL (for replacing with local URL).
	/// </summary>
	public string UploadsUrl { get; init; } = string.Empty;

	/// <summary>
	/// Gets the /wp-content/uploads path (to access files directly).
	/// </summary>
	public string UploadsPath { get; init; } = string.Empty;

	/// <summary>
	/// Gets the files URL (alias to hide wp-content/uploads directory).
	/// </summary>
	public string VirtualUploadsUrl { get; init; } = string.Empty;

	/// <inheritdoc/>
	WpConfig IOptions<WpConfig>.Value =>
		this;
}
