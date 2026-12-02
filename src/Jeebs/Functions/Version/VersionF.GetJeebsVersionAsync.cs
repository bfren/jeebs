// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Threading.Tasks;

namespace Jeebs.Functions;

public static partial class VersionF
{
	/// <summary>
	/// Gets the lazy property to avoid multiple reflection calls.
	/// </summary>
	private static LazyAsync<string> Version { get; } =
		new(() => GetVersion(typeof(VersionF).Assembly.GetManifestResourceStream("Jeebs.Version"), AssemblyVersion));

	/// <summary>
	/// Gets the compiled version of the current assembly - does not include suffixes (e.g. '-beta.1').
	/// </summary>
	internal static Version? AssemblyVersion =>
		typeof(VersionF).Assembly.GetName().Version;

	/// <summary>
	/// Get Jeebs version from the embedded Version resource, or the assembly version (no suffix) if it cannot be read.
	/// </summary>
	/// <returns>Jeebs version.</returns>
	public static Task<string> GetJeebsVersionAsync() =>
		Version.Value;
}
