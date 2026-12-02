// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Query;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Query.Options;

/// <summary>
/// Query Terms Options.
/// </summary>
public interface IQueryTermsOptions : IQueryOptions<WpTermId>
{
	/// <summary>
	/// Gets the search taxonomy type.
	/// </summary>
	Enums.Taxonomy? Taxonomy { get; init; }

	/// <summary>
	/// Gets the search taxonomy term.
	/// </summary>
	string? Slug { get; init; }

	/// <summary>
	/// Gets the search taxonomy count (default: 1)
	/// (to override and show everything, set to zero)
	/// </summary>
	long CountAtLeast { get; init; }
}
