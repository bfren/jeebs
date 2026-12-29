// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Ids;
using Jeebs.Auth.Data.Tables;
using Jeebs.Data.Enums;
using Jeebs.Testing.Databases;

namespace Jeebs.Auth.Data.Clients.PostgreSql.AuthRoleRepository_Tests;

public class DeleteAsync_Tests(PostgreSqlServer server) :
	PostgreSqlDbClient_Tests.PostgreSqlDbClient_Setup(server)
{
	private static async Task<AuthUserId> CreateUserAsync(AuthDataProvider auth) =>
		(await auth.User.CreateAsync($"{Rnd.Str}@example.com", Rnd.Str)).Unwrap();

	private static async Task<AuthRoleEntity> CreateRoleAsync(AuthDataProvider auth)
	{
		var id = (await auth.Role.CreateAsync(Rnd.Str)).Unwrap();
		return (await auth.Role.RetrieveAsync<AuthRoleEntity>(id)).Unwrap();
	}

	private static async Task<IEnumerable<AuthUserRoleEntity>> GetUserRolesAsync(AuthDataProvider auth) =>
		(await auth.Db.QueryAsync<AuthUserRoleEntity>(builder => builder
			.From<AuthUserRoleTable>()
			.Where<AuthUserRoleTable>(ur => ur.Id, Compare.MoreThan, 0L)
		)).Unwrap();

	[Fact]
	public async Task Deletes_Links_To_Role__Keeps_Links_To_Other_Roles()
	{
		// Arrange
		var (_, auth) = await SetupAsync();
		var user0 = await CreateUserAsync(auth);
		var user1 = await CreateUserAsync(auth);
		var role = await CreateRoleAsync(auth);
		var otherRole = await CreateRoleAsync(auth);
		_ = (await auth.UserRole.CreateAsync(user0, role.Id)).Unwrap();
		_ = (await auth.UserRole.CreateAsync(user1, role.Id)).Unwrap();
		var kept = (await auth.UserRole.CreateAsync(user0, otherRole.Id)).Unwrap();

		// Act
		var result = await auth.Role.DeleteAsync(role);

		// Assert
		Assert.True(result.Unwrap());
		_ = (await auth.Role.RetrieveAsync<AuthRoleEntity>(role.Id)).AssertFailure();
		var link = Assert.Single(await GetUserRolesAsync(auth));
		Assert.Equal(kept, link.Id);
	}

	[Fact]
	public async Task Old_Version__Returns_False__Keeps_Role_And_Links()
	{
		// Arrange
		var (_, auth) = await SetupAsync();
		var user = await CreateUserAsync(auth);
		var role = await CreateRoleAsync(auth);
		_ = (await auth.UserRole.CreateAsync(user, role.Id)).Unwrap();
		_ = (await auth.Role.UpdateAsync(role with { Name = Rnd.Str })).Unwrap();

		// Act
		var result = await auth.Role.DeleteAsync(role);

		// Assert
		Assert.False(result.Unwrap());
		_ = (await auth.Role.RetrieveAsync<AuthRoleEntity>(role.Id)).Unwrap();
		_ = Assert.Single(await GetUserRolesAsync(auth));
	}

	[Fact]
	public async Task Deleting_Links_Fails__Returns_Failure__Keeps_Role()
	{
		// Arrange
		var (client, auth) = await SetupAsync();
		var role = await CreateRoleAsync(auth);
		_ = (await auth.Db.ExecuteAsync($"DROP TABLE {client.Escape(auth.Db.UserRole)}", null)).Unwrap();

		// Act
		var result = await auth.Role.DeleteAsync(role);

		// Assert
		_ = result.AssertFailure();
		_ = (await auth.Role.RetrieveAsync<AuthRoleEntity>(role.Id)).Unwrap();
	}
}
