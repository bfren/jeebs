// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Data.Map;

/// <summary>
/// Table interface.
/// </summary>
public interface ITable
{
	/// <summary>
	/// Get Table Name.
	/// </summary>
	ITableName GetName();
}
