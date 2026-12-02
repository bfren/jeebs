// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Entities;
using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.Auth.Data.Tables;

/// <summary>
/// Auth User/Role relationship Table
/// </summary>
public sealed record class AuthUserRoleTable() : Table(AuthDb.Schema, TableName)
{
	/// <summary>
	/// Table name - also used, by convention, as the prefix of every column name.
	/// </summary>
	public static readonly string TableName = "user_role";

	/// <inheritdoc cref="AuthUserRoleEntity.Id"/>
	[Id]
	public string Id =>
		"user_role_id";

	/// <inheritdoc cref="AuthUserRoleEntity.UserId"/>
	public string UserId =>
		"user_role_user_id";

	/// <inheritdoc cref="AuthUserRoleEntity.RoleId"/>
	public string RoleId =>
		"user_role_role_id";
}
