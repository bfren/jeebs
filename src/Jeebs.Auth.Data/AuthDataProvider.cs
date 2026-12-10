// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Ids;
using Jeebs.Auth.Data.Models;
using Jeebs.Auth.Data.Tables;
using Jeebs.Cryptography;
using Jeebs.Data.Enums;

namespace Jeebs.Auth.Data;

/// <inheritdoc cref="IAuthDataProvider"/>
public sealed partial class AuthDataProvider : IAuthDataProvider
{
	/// <inheritdoc/>
	public IAuthDb Db { get; private set; }

	/// <inheritdoc/>
	public IAuthUserRepository User { get; private init; }

	/// <inheritdoc/>
	public IAuthRoleRepository Role { get; private init; }

	/// <inheritdoc/>
	public IAuthUserRoleRepository UserRole { get; private init; }

	/// <summary>
	/// Inject dependencies.
	/// </summary>
	/// <param name="db">IAuthDb.</param>
	/// <param name="user">IAuthUserRepository.</param>
	/// <param name="role">IAuthRoleRepository.</param>
	/// <param name="userRole">IAuthUserRoleRepository.</param>
	public AuthDataProvider(
		IAuthDb db,
		IAuthUserRepository user,
		IAuthRoleRepository role,
		IAuthUserRoleRepository userRole
	) =>
		(Db, User, Role, UserRole) = (db, user, role, userRole);

	/// <inheritdoc/>
	public async Task<Result<bool>> ChangeUserPasswordAsync(AuthChangePasswordModel model)
	{
		// If the password is empty, do nothing
		if (string.IsNullOrWhiteSpace(model.NewPassword))
		{
			return NewPasswordEmpty();
		}

		// If the passwords don't match, do nothing
		if (model.NewPassword != model.CheckPassword)
		{
			return PasswordsDoNotMatch();
		}

		// If the passwords are the same, do nothing
		if (model.NewPassword == model.CurrentPassword)
		{
			return NewPasswordSameAsOld();
		}

		// Get user for authentication
		return await User.RetrieveAsync<AuthUserEntity>(model.Id).BindAsync(async x =>
		{
			// Check whether or not the user is enabled
			if (!x.IsEnabled)
			{
				return UserNotEnabled(x.EmailAddress);
			}

			// Verify the entered password
			if (!x.PasswordHash.VerifyPassword(model.CurrentPassword))
			{
				return InvalidPassword();
			}

			// Update the password
			return await User.UpdateAsync(x with
			{
				Version = model.Version,
				PasswordHash = model.NewPassword.HashPassword()
			});
		});
	}

	/// <inheritdoc/>
	public Task<Result<List<TRole>>> GetRolesForUserAsync<TRole>(AuthUserId userId)
		where TRole : AuthRoleModel =>
		from r in Db.QueryAsync<TRole>(builder => builder
			.From<AuthRoleTable>()
			.Join<AuthRoleTable, AuthUserRoleTable>(QueryJoin.Inner, r => r.Id, ur => ur.RoleId)
			.Where<AuthUserRoleTable>(ur => ur.UserId, Compare.Equal, userId)
		)
		select r.ToList();

	/// <inheritdoc/>
	public Task<Result<TUser>> RetrieveUserAsync<TUser, TRole>(AuthUserId id)
		where TUser : AuthUserModel<TRole>
		where TRole : AuthRoleModel =>
		from u in User.RetrieveAsync<TUser>(id)
		from r in GetRolesForUserAsync<TRole>(u.Id)
		select u with { Roles = r };

	/// <inheritdoc/>
	public Task<Result<TUser>> RetrieveUserAsync<TUser, TRole>(string email)
		where TUser : AuthUserModel<TRole>
		where TRole : AuthRoleModel =>
		from u in User.RetrieveAsync<TUser>(email)
		from r in GetRolesForUserAsync<TRole>(u.Id)
		select u with { Roles = r };

	/// <inheritdoc/>
	public async Task<Result<bool>> ValidateUserAsync(string email, string password)
	{
		// Check email
		if (string.IsNullOrEmpty(email))
		{
			return NullOrEmptyEmail();
		}

		// Check password
		if (string.IsNullOrEmpty(password))
		{
			return InvalidPassword();
		}

		// Check the user is enabled and the password is correct
		return await User
			.RetrieveAsync<AuthUserEntity>(
				email
			)
			.InspectFailureAsync(
				// verify a password even when the user doesn't exist so the response time doesn't reveal it
				_ => DummyHash.Value.VerifyPassword(password)
			)
			.BindAsync(async x =>
			{
				var verified = x.PasswordHash.VerifyPassword(password);

				if (!x.IsEnabled)
				{
					return UserNotEnabled(email);
				}

				if (!verified)
				{
					return InvalidPassword();
				}

				// upgrade hashes made with older settings - a failed update must not stop the user signing in,
				// and the rehash will be tried again next time
				if (x.PasswordHash.PasswordNeedsRehash())
				{
					_ = await User.UpdateAsync(x with { PasswordHash = password.HashPassword() });
				}

				return R.True;
			});
	}

	/// <summary>
	/// Hash with the current settings, verified when a user doesn't exist so it takes as long as a real check.
	/// </summary>
	private static readonly Lazy<string> DummyHash =
		new("dummy password for unknown users".HashPassword);

	[Failure("New password cannot be empty.")]
	private static partial Failure NewPasswordEmpty();

	[Failure("Passwords do not match.")]
	private static partial Failure PasswordsDoNotMatch();

	[Failure("New password cannot be the same as the old password.")]
	private static partial Failure NewPasswordSameAsOld();

	[Failure("Invalid password.")]
	private static partial Failure InvalidPassword();

	[Failure("Null or empty email.")]
	private static partial Failure NullOrEmptyEmail();

	[Failure("User {Email} is not enabled.")]
	private static partial Failure UserNotEnabled(string email);
}
