// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.Testing.Databases;

public sealed record class BookTable() : Table("books")
{
	[Id]
	public string Id =>
		"book_id";

	[Version]
	public string Version =>
		"book_version";

	public string Title =>
		"book_title";

	public string Pages =>
		"book_pages";
}
