// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Data;

namespace Jeebs.Data.Adapters.Dapper.TypeHandlers;

/// <summary>
/// Guid TypeHandler.
/// </summary>
public sealed class GuidTypeHandler : global::Dapper.SqlMapper.TypeHandler<Guid>
{
	/// <summary>
	/// Parse Guid.
	/// </summary>
	/// <param name="value">Guid value.</param>
	public override Guid Parse(object value) =>
		value?.ToString() switch
		{
			string guid when !string.IsNullOrWhiteSpace(guid) =>
				Guid.Parse(guid.ToLowerInvariant()),

			_ =>
				Guid.Empty
		};

	/// <summary>
	/// Set Guid value.
	/// </summary>
	/// <param name="parameter">IDbDataParameter.</param>
	/// <param name="value">Guid value.</param>
	public override void SetValue(IDbDataParameter parameter, Guid value) =>
		parameter.Value = value;
}
