// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Models;
using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.Auth.Data.Tables;

/// <summary>
/// Auth User Table.
/// </summary>
public sealed record class AuthUserTable() : Table(AuthDb.Schema, TableName)
{
	/// <summary>
	/// Table name - also used, by convention, as the prefix of every column name.
	/// </summary>
	public static readonly string TableName = "user";

	#region From AuthUserModel

	/// <inheritdoc cref="IWithId.Id"/>
	[Id]
	public string Id =>
		"user_id";

	/// <inheritdoc cref="AuthUserModel{TRole}.EmailAddress"/>
	public string EmailAddress =>
		"user_email";

	/// <inheritdoc cref="AuthUserModel{TRole}.FriendlyName"/>
	public string FriendlyName =>
		"user_friendly_name";

	/// <inheritdoc cref="AuthUserModel{TRole}.GivenName"/>
	public string GivenName =>
		"user_given_name";

	/// <inheritdoc cref="AuthUserModel{TRole}.FamilyName"/>
	public string FamilyName =>
		"user_family_name";

	/// <inheritdoc cref="AuthUserModel{TRole}.IsSuper"/>
	public string IsSuper =>
		"user_is_super";

	#endregion From AuthUserModel

	#region From AuthUserEntity

	/// <inheritdoc cref="AuthUserEntity.Version"/>
	[Version]
	public string Version =>
		"user_version";

	/// <inheritdoc cref="AuthUserEntity.PasswordHash"/>
	public string PasswordHash =>
		"user_password_hash";

	/// <inheritdoc cref="AuthUserEntity.IsEnabled"/>
	public string IsEnabled =>
		"user_is_enabled";

	/// <inheritdoc cref="AuthUserEntity.LastSignedIn"/>
	// only UpdateLastSignInAsync writes this, so saving a user can't overwrite a newer sign in, or store a date that
	// SQLite can't read back - #743
	[Computed]
	public string LastSignedIn =>
		"user_last_signed_in";

	#endregion From AuthUserEntity
}
