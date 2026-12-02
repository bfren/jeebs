// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using Jeebs.Auth.Data.Ids;

namespace Jeebs.Auth.Data;

/// <summary>
/// Authentication User.
/// </summary>
public interface IAuthUser<TRole> : IWithId<AuthUserId, long>
	where TRole : IAuthRole
{
	/// <summary>
	/// Gets the email address
	/// </summary>
	string EmailAddress { get; init; }

	/// <summary>
	/// Gets the friendly name - option for user interface interaction
	/// </summary>
	string? FriendlyName { get; init; }

	/// <summary>
	/// Gets the given (Christian / first) name
	/// </summary>
	string? GivenName { get; init; }

	/// <summary>
	/// Gets the family name (surname)
	/// </summary>
	string? FamilyName { get; init; }

	/// <summary>
	/// Gets whether the user account has super permissions
	/// </summary>
	bool IsSuper { get; init; }

	/// <summary>
	/// Gets the roles this user is assigned to
	/// </summary>
	List<TRole> Roles { get; init; }
}
