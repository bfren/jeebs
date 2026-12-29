// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Ids;
using Jeebs.Auth.Data.Tables;
using Jeebs.Data.Enums;
using Jeebs.Testing.Databases;

namespace Jeebs.Auth.Data.Clients.PostgreSql.AuthUserRepository_Tests;

public class DeleteAsync_Tests(PostgreSqlServer server) :
	PostgreSqlDbClient_Tests.PostgreSqlDbClient_Setup(server)
{
	private static async Task<AuthUserEntity> CreateUserAsync(AuthDataProvider auth)
	{
		var id = (await auth.User.CreateAsync($"{Rnd.Str}@example.com", Rnd.Str)).Unwrap();
		return (await auth.User.RetrieveAsync<AuthUserEntity>(id)).Unwrap();
	}

	private static async Task<AuthRoleId> CreateRoleAsync(AuthDataProvider auth) =>
		(await auth.Role.CreateAsync(Rnd.Str)).Unwrap();

	private static async Task<IEnumerable<AuthUserRoleEntity>> GetUserRolesAsync(AuthDataProvider auth) =>
		(await auth.Db.QueryAsync<AuthUserRoleEntity>(builder => builder
			.From<AuthUserRoleTable>()
			.Where<AuthUserRoleTable>(ur => ur.Id, Compare.MoreThan, 0L)
		)).Unwrap();

	[Fact]
	public async Task Deletes_Links_To_User__Keeps_Links_To_Other_Users()
	{
		// Arrange
		var (_, auth) = await SetupAsync();
		// this role is not linked, so user and role IDs differ and deleting by the wrong column is caught
		_ = await CreateRoleAsync(auth);
		var role0 = await CreateRoleAsync(auth);
		var role1 = await CreateRoleAsync(auth);
		var user = await CreateUserAsync(auth);
		var otherUser = await CreateUserAsync(auth);
		_ = (await auth.UserRole.CreateAsync(user.Id, role0)).Unwrap();
		_ = (await auth.UserRole.CreateAsync(user.Id, role1)).Unwrap();
		var kept = (await auth.UserRole.CreateAsync(otherUser.Id, role0)).Unwrap();

		// Act
		var result = await auth.User.DeleteAsync(user);

		// Assert
		Assert.True(result.Unwrap());
		_ = (await auth.User.RetrieveAsync<AuthUserEntity>(user.Id)).AssertFailure();
		var link = Assert.Single(await GetUserRolesAsync(auth));
		Assert.Equal(kept, link.Id);
	}

	[Fact]
	public async Task Old_Version__Returns_False__Keeps_User_And_Links()
	{
		// Arrange
		var (_, auth) = await SetupAsync();
		var user = await CreateUserAsync(auth);
		var role = await CreateRoleAsync(auth);
		_ = (await auth.UserRole.CreateAsync(user.Id, role)).Unwrap();
		_ = (await auth.User.UpdateAsync(user with { FriendlyName = Rnd.Str })).Unwrap();

		// Act
		var result = await auth.User.DeleteAsync(user);

		// Assert
		Assert.False(result.Unwrap());
		_ = (await auth.User.RetrieveAsync<AuthUserEntity>(user.Id)).Unwrap();
		_ = Assert.Single(await GetUserRolesAsync(auth));
	}

	[Fact]
	public async Task Deleting_Links_Fails__Returns_Failure__Keeps_User()
	{
		// Arrange
		var (client, auth) = await SetupAsync();
		var user = await CreateUserAsync(auth);
		_ = (await auth.Db.ExecuteAsync($"DROP TABLE {client.Escape(auth.Db.UserRole)}", null)).Unwrap();

		// Act
		var result = await auth.User.DeleteAsync(user);

		// Assert
		_ = result.AssertFailure();
		_ = (await auth.User.RetrieveAsync<AuthUserEntity>(user.Id)).Unwrap();
	}
}
