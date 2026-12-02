// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.WordPress;

namespace Jeebs.WordPress;

/// <summary>
/// WordPress wrapper.
/// </summary>
public interface IWp
{
	/// <summary>
	/// Gets the WordPress database instance.
	/// </summary>
	IWpDb Db { get; }

	/// <summary>
	/// Register custom post types.
	/// </summary>
	void RegisterCustomPostTypes();

	/// <summary>
	/// Register custom taxonomies.
	/// </summary>
	void RegisterCustomTaxonomies();
}

/// <summary>
/// WordPress wrapper.
/// </summary>
/// <typeparam name="TConfig">WpConfig type.</typeparam>
public interface IWp<out TConfig> : IWp
	where TConfig : WpConfig
{
	/// <summary>
	/// Gets the WordPress configuration.
	/// </summary>
	TConfig Config { get; }
}
