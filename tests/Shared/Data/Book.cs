// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data;
using Wrap.Ids;

namespace Jeebs.Testing.Databases;

public sealed record class BookId : LongId<BookId>;

public sealed record class Book : WithId<BookId, long>, IWithVersion<BookId, long>
{
	public long Version { get; init; }

	public string Title { get; init; } =
		string.Empty;

	public int Pages { get; init; }
}
