// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Repository;
using Wrap.Ids;

namespace Jeebs.Data.Testing.Query;

/// <summary>
/// <see cref="IFluentQuery{TEntity, TId}"/> unit test helper functions and assertions.
/// </summary>
public static partial class FluentQueryHelper
{
	/// <summary>Used in <see cref="IFake"/></summary>
	private sealed record class FakeId : LongId<FakeId>;

	/// <summary>Used in <see cref="IFake"/></summary>
	private sealed record class FakeEntity : WithId<FakeId, long>;

	/// <summary>Used to get strongly-typed method names</summary>
	private interface IFake : IFluentQuery<FakeEntity, FakeId> { }
}
