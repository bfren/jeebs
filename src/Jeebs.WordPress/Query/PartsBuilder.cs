// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Globalization;
using System.Linq.Expressions;
using Jeebs.Data.Common;
using Jeebs.Data.Functions;
using Jeebs.Data.Map;
using Jeebs.Data.Query;
using Jeebs.WordPress.Exceptions;
using Jeebs.WordPress.Functions;
using Wrap.Ids;

namespace Jeebs.WordPress.Query;

/// <summary>
/// Common functions for building QueryParts.
/// </summary>
/// <typeparam name="TId">Entity ID type.</typeparam>
public abstract class PartsBuilder<TId> : QueryPartsBuilder<TId>
	where TId : ULongId<TId>, new()
{
	/// <summary>
	/// Gets the IDbClient.
	/// </summary>
	protected IDbClient Client { get; private init; }

	internal IDbClient ClientTest =>
		Client;

	/// <summary>
	/// Gets the IWpDbSchema.
	/// </summary>
	protected IWpDbSchema T { get; private init; }

	internal IWpDbSchema TTest =>
		T;

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="schema">IWpDbSchema.</param>
	protected PartsBuilder(IWpDbSchema schema) : this(new Extract(), schema) { }

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="extract">IExtract.</param>
	/// <param name="schema">IWpDbSchema.</param>
	protected PartsBuilder(IExtract extract, IWpDbSchema schema) : this(extract, DbF.CreateClient(), schema) { }

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="extract">IExtract.</param>
	/// <param name="client">IDbClient.</param>
	/// <param name="schema">IWpDbSchema.</param>
	protected PartsBuilder(IExtract extract, IDbClient client, IWpDbSchema schema) : base(extract) =>
		(Client, T) = (client, schema);

	/// <summary>
	/// Escape a table.
	/// </summary>
	/// <typeparam name="TTable">Table type.</typeparam>
	/// <param name="table">Table object.</param>
#pragma warning disable IDE1006 // Naming Styles
#pragma warning disable CA1707 // Identifiers should not contain underscores
	protected string __<TTable>(TTable table)
#pragma warning restore CA1707 // Identifiers should not contain underscores
#pragma warning restore IDE1006 // Naming Styles
			where TTable : ITable =>
		Client.Escape(table);

	/// <summary>
	/// Get and escape a column using a Linq Expression selector.
	/// </summary>
	/// <typeparam name="TTable">Table type.</typeparam>
	/// <param name="table">Table object.</param>
	/// <param name="selector">Column selector.</param>
#pragma warning disable CA1707 // Identifiers should not contain underscores
	protected string __<TTable>(TTable table, Expression<Func<TTable, string>> selector)
#pragma warning restore CA1707 // Identifiers should not contain underscores
			where TTable : ITable =>
		DataF.GetColumnFromExpression(table, selector).Match(
			fOk: Client.EscapeWithTable,
			fFail: f => throw new EscapeColumnException(f)
		);

	/// <summary>
	/// Return a clause that checks if the parent of a post is protected with a password. A revision has no password of
	/// its own, but holds a copy of its parent's content and can hold a copy of its meta (#759, #782).
	/// </summary>
	private protected string ParentIsProtected() =>
		$"EXISTS (SELECT 1 FROM {__(T.Posts)} AS `parent` " +
		$"WHERE `parent`.`{T.Posts.Id}` = {__(T.Posts, p => p.ParentId)} " +
		$"AND `parent`.`{T.Posts.Password}` NOT LIKE '')";

	/// <summary>
	/// Return a prefix for the parameter names of the next custom filter, as a query fails if two filters share a
	/// name, and these methods can be called more than once (#758).
	/// </summary>
	/// <param name="parts">QueryParts.</param>
	private protected static string GetParameterPrefix(QueryParts parts) =>
		string.Create(CultureInfo.InvariantCulture, $"f{parts.WhereCustom.Count}_");

	#region Testing

	internal string EscapeTest<TTable>(TTable table)
		where TTable : ITable =>
		__(table);

	internal string EscapeTest<TTable>(TTable table, Expression<Func<TTable, string>> selector)
		where TTable : ITable =>
		__(table, selector);

	#endregion Testing
}
