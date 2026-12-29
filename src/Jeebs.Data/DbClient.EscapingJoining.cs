// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using Jeebs.Data.Enums;
using Jeebs.Data.Map;

namespace Jeebs.Data;

public abstract partial class DbClient : IDbClient
{
	/// <inheritdoc/>
	public string Escape(ITable table) =>
		Escape(table.GetName());

	/// <inheritdoc/>
	public abstract string Escape(ITableName table);

	/// <inheritdoc/>
	public abstract string Escape(ITableName table, string column);

	/// <inheritdoc/>
	public virtual string Escape(IColumn column) =>
		Escape(column, false);

	/// <inheritdoc/>
	public abstract string Escape(IColumn column, bool withAlias);

	/// <inheritdoc/>
	public virtual string EscapeWithTable(IColumn column) =>
		EscapeWithTable(column, false);

	/// <inheritdoc/>
	public abstract string EscapeWithTable(IColumn column, bool withAlias);

	/// <inheritdoc/>
	public abstract string Escape(string obj);

	/// <inheritdoc/>
	public virtual string GetOperator(Compare cmp) =>
		cmp.ToOperator();

	/// <inheritdoc/>
	public virtual string GetParamRef(string paramName) =>
		$"@{paramName}";

	/// <inheritdoc/>
	public virtual string JoinList(List<string> objects, bool wrap)
	{
		var list = string.Join(", ", objects);
		return wrap switch
		{
			true =>
				$"({list})",

			false =>
				list
		};
	}
}
