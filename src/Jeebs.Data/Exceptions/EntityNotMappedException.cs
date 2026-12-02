// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;

namespace Jeebs.Data.Query.Exceptions;

/// <summary>
/// Thrown when an entity has not been mapped to a table.
/// </summary>
public class EntityNotMappedException : Exception
{
	/// <summary>
	/// Create exception.
	/// </summary>
	public EntityNotMappedException() { }

	/// <summary>
	/// Create exception.
	/// </summary>
	/// <param name="message"></param>
	public EntityNotMappedException(string message) : base(message) { }

	/// <summary>
	/// Create exception.
	/// </summary>
	/// <param name="message"></param>
	/// <param name="inner"></param>
	public EntityNotMappedException(string message, Exception inner) : base(message, inner) { }
}
