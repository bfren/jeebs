// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Data;
using System.Linq;

namespace Jeebs.WordPress.TypeHandlers;

/// <summary>
/// Boolean TypeHandler.
/// </summary>
/// <remarks>
/// Dapper type handlers are global, so this is used for every database in the app, not only WordPress:
/// real booleans and numbers are read as Dapper would read them without it.
/// </remarks>
public sealed class BooleanTypeHandler : Dapper.SqlMapper.TypeHandler<bool>
{
	private static readonly string[] YesValues = ["1", "y", "yes", "true"];

	/// <summary>
	/// Parse the various options of boolean values in WordPress database -
	/// any text other than 1 / Y / yes / true (e.g. a comment marked 'spam' or 'trash') is false.
	/// </summary>
	/// <param name="value">Database value.</param>
	public override bool Parse(object value) =>
		value switch
		{
			bool b =>
				b,

			string s =>
				YesValues.Contains(s.ToLower(F.DefaultCulture)),

			DBNull =>
				false,

			IConvertible c =>
				c.ToBoolean(F.DefaultCulture),

			_ =>
				false
		};

	/// <summary>
	/// Set the value as a boolean, as Dapper would without this handler.
	/// </summary>
	/// <param name="parameter">IDbDataParameter object.</param>
	/// <param name="value">True / False.</param>
	public override void SetValue(IDbDataParameter parameter, bool value) =>
		parameter.Value = value;
}
