// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Linq;
using System.Threading.Tasks;
using Jeebs.Data.Functions;

namespace Jeebs.Data.Clients.Rqlite;

public abstract partial class RqliteDb : Db
{
	/// <inheritdoc/>
	public override Task<Result<bool>> ExecuteAsync(string query, object? param) =>
		ExecuteAsync(true, (query, param ?? new()));

	/// <summary>
	/// Run <paramref name="commands"/>, optionally as a single rqlite transaction.
	/// </summary>
	/// <param name="asSingleTransaction">If true, run all commands in one transaction.</param>
	/// <param name="commands">Queries and parameters.</param>
	/// <returns>True if every command affected at least one row.</returns>
	public async Task<Result<bool>> ExecuteAsync(bool asSingleTransaction, params (string query, object param)[] commands)
	{
		using var c = Connect();
		return await c.ExecuteAsync(
				asSingleTransaction,
				[.. commands.Select(x => (x.query, DataF.GetDriverParameters(x.param)))]
			)
			// LastInsertId is kept per connection, so it is not reset by an UPDATE or DELETE that changes nothing
			.MapAsync(x => x.All(r => r.RowsAffected > 0));
	}
}
