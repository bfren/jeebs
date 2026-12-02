// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Wrap.Ids;

namespace Jeebs.WordPress.Entities.Ids;

/// <summary>
/// WordPress Post ID.
/// </summary>
public sealed record class WpPostId : ULongId<WpPostId>;
