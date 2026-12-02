// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Map;

namespace Jeebs.Data;

/// <inheritdoc cref="IDbClient"/>
public abstract partial class DbClient : IDbClient
{
	/// <summary>
	/// Gets the IEntityMapper.
	/// </summary>
	public IEntityMapper EntityMapper { get; private init; }

	/// <summary>
	/// Create using default instances.
	/// </summary>
	protected DbClient() : this(Map.EntityMapper.Instance) { }

	/// <summary>
	/// Create using the specified entity mapper.
	/// </summary>
	/// <param name="entities">Entity / table mapper.</param>
	protected DbClient(IEntityMapper entities) =>
		EntityMapper = entities;
}
