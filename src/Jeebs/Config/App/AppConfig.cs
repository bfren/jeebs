// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using Microsoft.Extensions.Options;

namespace Jeebs.Config.App;

/// <summary>
/// Jeebs Application Configuration.
/// </summary>
public sealed record class AppConfig : IOptions<AppConfig>
{
	/// <summary>
	/// Path to this configuration section.
	/// </summary>
	public static readonly string Key = JeebsConfig.Key + ":app";

	/// <summary>
	/// Gets the application name.
	/// </summary>
	public string Name { get; init; } = string.Empty;

	/// <summary>
	/// Gets the application Suite property to add to log messages.
	/// </summary>
	public string? Suite { get; init; }

	/// <summary>
	/// Gets the full name - if <see cref="Suite"/> is set, returns <see cref="Suite"/>/<see cref="Name"/>,
	/// otherwise simply <see cref="Name"/>.
	/// </summary>
	public string FullName =>
		F.Format("{0}/", Suite, string.Empty) + Name;

	/// <summary>
	/// Application Version.
	/// </summary>
	public Version Version { get; init; } = new Version(0, 1, 0, 0);

	/// <inheritdoc/>
	AppConfig IOptions<AppConfig>.Value =>
		this;
}
