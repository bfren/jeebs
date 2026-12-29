// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data;
using Dapper;
using Jeebs.Data.Common;

namespace Jeebs.Data.Adapters.Dapper.DapperAdapter_Tests;

public class CanCache_Tests
{
	public static TheoryData<object> Parameters_With_Hidden_Values()
	{
		// these serialise without their values, so queries with different values would share a cache entry
		var dynamicParameters = new DynamicParameters();
		dynamicParameters.Add("id", Rnd.Int);
		var custom = Substitute.For<SqlMapper.ICustomQueryParameter>();

		return
		[
			dynamicParameters,
			new { Id = Rnd.Int, Custom = custom },
			new { Table = new DataTable().AsTableValuedParameter("ids") },
			new Dictionary<string, object> { { "id", Rnd.Int }, { "custom", custom } }
		];
	}

	[Theory]
	[MemberData(nameof(Parameters_With_Hidden_Values), DisableDiscoveryEnumeration = true)]
	public async Task Parameters_With_Hidden_Values__Query_Does_Not_Use_Cache(object param)
	{
		// Arrange
		var cache = Substitute.For<ICacheService>();
		var adapter = new DapperAdapter(cache: cache);
		var connection = Substitute.For<IDbConnection>();
		_ = connection.ConnectionString.Returns(Rnd.Str);

		// Act
		_ = await adapter.QueryAsync<string>(connection, null, Rnd.Str, param, CommandType.Text);
		_ = await adapter.QuerySingleAsync<string>(connection, null, Rnd.Str, param, CommandType.Text);

		// Assert
		Assert.Empty(cache.ReceivedCalls());
	}

	public static TheoryData<object> Parameters_With_Visible_Values() =>
	[
		new object(),
		new { Id = Rnd.Int, Name = (string?)null },
		new Dictionary<string, object> { { "id", Rnd.Int } },
		new UnreadableProperties()
	];

	[Theory]
	[MemberData(nameof(Parameters_With_Visible_Values), DisableDiscoveryEnumeration = true)]
	public void Parameters_With_Visible_Values__Returns_True(object param)
	{
		// Arrange

		// Act
		var result = DapperAdapter.CanCache(param);

		// Assert
		Assert.True(result);
	}

	/// <summary>
	/// Dapper only reads the properties a query names, so checking the parameters must not read the others.
	/// </summary>
	public sealed class UnreadableProperties
	{
		public string SetOnly { set { } }

		public string Throws =>
			throw new InvalidOperationException();
	}

	[Fact]
	public void Null_Parameters__Returns_True()
	{
		// Arrange

		// Act
		var result = DapperAdapter.CanCache(null);

		// Assert
		Assert.True(result);
	}
}
