// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Ids;

namespace Jeebs.Auth.Data.Entities;

/// <summary>
/// Auth User/Role relationship entity.
/// </summary>
public sealed record class AuthUserRoleEntity : IWithId<AuthUserRoleId, long>, IAuthUserRole
{
	/// <summary>
	/// Gets the user role ID.
	/// </summary>
	public AuthUserRoleId Id { get; init; } =
		new();

	/// <summary>
	/// Gets the user ID.
	/// </summary>
	public AuthUserId UserId { get; init; } =
		new();

	/// <summary>
	/// Gets the role ID.
	/// </summary>
	public AuthRoleId RoleId { get; init; } =
		new();
}
