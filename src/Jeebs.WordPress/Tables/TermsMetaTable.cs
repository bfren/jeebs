// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.WordPress.Tables;

/// <summary>
/// Term Meta Table.
/// </summary>
public sealed record class TermsMetaTable : Table
{
	/// <summary>
	/// Gets the TermMetaId.
	/// </summary>
	[Id]
	public string Id =>
		"meta_id";

	/// <summary>
	/// Gets the TermId.
	/// </summary>
	public string TermId =>
		"term_id";

	/// <summary>
	/// Gets the key.
	/// </summary>
	public string Key =>
		"meta_key";

	/// <summary>
	/// Gets the value.
	/// </summary>
	public string Value =>
		"meta_value";

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="prefix">Table prefix.</param>
	public TermsMetaTable(string prefix) : base($"{prefix}termmeta") { }
}
