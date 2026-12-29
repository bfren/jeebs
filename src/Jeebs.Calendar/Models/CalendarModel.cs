// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using Jeebs.Collections;

namespace Jeebs.Calendar.Models;

/// <summary>
/// Event Calendar.
/// </summary>
/// <param name="Events">List of events.</param>
/// <param name="LastModified">Last modified date, for cache purposes - treated as UTC if it has no time zone.</param>
public sealed record class CalendarModel(
	IImmutableList<EventModel> Events,
	DateTime LastModified
);
