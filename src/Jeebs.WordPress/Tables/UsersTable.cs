// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Attributes;
using Jeebs.Data.Map;

namespace Jeebs.WordPress.Tables;

/// <summary>
/// User Table.
/// </summary>
public sealed record class UsersTable : Table
{
	/// <summary>
	/// Gets the UserId.
	/// </summary>
	[Id]
	public string Id =>
		"ID";

	/// <summary>
	/// Gets the username.
	/// </summary>
	public string Username =>
		"user_login";

	/// <summary>
	/// Gets the password.
	/// </summary>
	public string Password =>
		"user_pass";

	/// <summary>
	/// Gets the slug.
	/// </summary>
	public string Slug =>
		"user_nicename";

	/// <summary>
	/// Gets the email.
	/// </summary>
	public string Email =>
		"user_email";

	/// <summary>
	/// Gets the URL.
	/// </summary>
	public string Url =>
		"user_url";

	/// <summary>
	/// Gets the RegisteredOn.
	/// </summary>
	public string RegisteredOn =>
		"user_registered";

	/// <summary>
	/// Gets the ActivationKey.
	/// </summary>
	public string ActivationKey =>
		"user_activation_key";

	/// <summary>
	/// Gets the status.
	/// </summary>
	public string Status =>
		"user_status";

	/// <summary>
	/// Gets the DisplayName.
	/// </summary>
	public string DisplayName =>
		"display_name";

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="prefix">Table prefix.</param>
	public UsersTable(string prefix) : base($"{prefix}users") { }
}
