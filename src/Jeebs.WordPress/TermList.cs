// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress;

/// <summary>
/// Term List - allows taxonomies to be added to posts.
/// </summary>
public sealed class TermList : List<TermList.Term>
{
	/// <summary>
	/// Gets the taxonomy of this term list.
	/// </summary>
	public Taxonomy Taxonomy { get; }

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="taxonomy">Taxonomy of these terms.</param>
	public TermList(Taxonomy taxonomy) =>
		Taxonomy = taxonomy;

	/// <summary>
	/// Term Model.
	/// </summary>
	public abstract record class Term : WpTermEntityWithId
	{
		/// <summary>
		/// Gets the title.
		/// </summary>
		public string Title { get; init; } = string.Empty;

		/// <summary>
		/// Gets the slug.
		/// </summary>
		public string Slug { get; init; } = string.Empty;

		/// <summary>
		/// Gets the count.
		/// </summary>
		public long Count { get; init; }
	}
}
