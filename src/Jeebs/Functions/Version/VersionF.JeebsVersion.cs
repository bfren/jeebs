// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Reflection;

namespace Jeebs.Functions;

public static partial class VersionF
{
	/// <summary>
	/// Gets the Jeebs version, including any prerelease suffix (e.g. '10.0.0-beta.1'), or '0.0.0.0' if the assembly
	/// doesn't have one.
	/// </summary>
	public static string JeebsVersion { get; } =
		typeof(VersionF).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>() switch
		{
			{ } version =>
				version.InformationalVersion.Split('+')[0], // the SDK adds the commit after a '+'

			_ =>
				"0.0.0.0"
		};
}
