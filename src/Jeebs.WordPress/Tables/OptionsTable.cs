// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.WordPress.Tables;

/// <summary>
/// Option Table.
/// </summary>
public sealed record class OptionsTable : Table
{
	/// <summary>
	/// Gets the OptionId.
	/// </summary>
	[Id]
	public string Id =>
		"option_id";

	/// <summary>
	/// Gets the key.
	/// </summary>
	public string Key =>
		"option_name";

	/// <summary>
	/// Gets the value.
	/// </summary>
	public string Value =>
		"option_value";

	// autoload is not mapped: nothing here needs it, and since WordPress 6.6 it has five values, so it can't
	// be read as a boolean - #677

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="prefix">Table prefix.</param>
	public OptionsTable(string prefix) : base($"{prefix}options") { }
}
