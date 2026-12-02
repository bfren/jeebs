// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Collections;

/// <summary>
/// Paging Values interface.
/// </summary>
public interface IPagingValues
{
	/// <summary>
	/// Gets the total number of items that match the search.
	/// </summary>
	ulong Items { get; }

	/// <summary>
	/// Gets the number of items to display on each page of results.
	/// </summary>
	ulong ItemsPer { get; }

	/// <summary>
	/// Gets the (1-based) number of the first item being displayed.
	/// </summary>
	ulong FirstItem { get; }

	/// <summary>
	/// Gets the index + 1 of the last item being displayed.
	/// </summary>
	ulong LastItem { get; }

	/// <summary>
	/// Gets the page number to display.
	/// </summary>
	ulong Page { get; }

	/// <summary>
	/// Gets the number of pages needed to display all the items.
	/// </summary>
	ulong Pages { get; }

	/// <summary>
	/// Gets the number of pages per group of page numbers.
	/// </summary>
	ulong PagesPer { get; }

	/// <summary>
	/// Gets the first page to display.
	/// </summary>
	ulong LowerPage { get; }

	/// <summary>
	/// Gets the last page to display.
	/// </summary>
	ulong UpperPage { get; }

	/// <summary>
	/// Gets the number of items to Skip() in a Linq query.
	/// </summary>
	int Skip { get; }

	/// <summary>
	/// Gets the number of items to Take() in a Linq query.
	/// </summary>
	int Take { get; }
}
