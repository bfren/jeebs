// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Query.Options;

/// <summary>
/// Query Attachments Options.
/// </summary>
public interface IQueryAttachmentsOptions
{
	/// <summary>
	/// Gets the attachment IDs.
	/// </summary>
	IImmutableList<WpPostId> Ids { get; init; }
}
