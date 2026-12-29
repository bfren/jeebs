// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Text.Json;
using System.Threading.Tasks;
using Jeebs.Data.Functions;

namespace Jeebs.Data.Clients.Rqlite;

public abstract partial class RqliteDb : Db
{
	/// <inheritdoc/>
	public override async Task<Result<TId>> InsertAsync<TId>(string query, object? param)
	{
		using var c = Connect();
		return await c.ExecuteAsync(
			query, DataF.GetDriverParameters(param)
		)
		.BindAsync(
			x => JsonSerializer.Deserialize<TId>(x.LastInsertId, Factory.JsonOptions) switch
			{
				TId id =>
					R.Wrap(id),

				_ =>
					IdConversionFailed(x.LastInsertId, typeof(TId).Name)
			}
		);
	}

	[Failure("Failed to convert '{Id}' to '{IdType}'.")]
	private static partial Failure IdConversionFailed(object? id, string idType);
}
