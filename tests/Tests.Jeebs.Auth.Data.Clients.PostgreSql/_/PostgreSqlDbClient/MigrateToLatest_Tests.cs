// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Ids;
using Jeebs.Auth.Data.Models;
using Jeebs.Testing.Databases;

namespace Jeebs.Auth.Data.Clients.PostgreSql.PostgreSqlDbClient_Tests;

public class MigrateToLatest_Tests(PostgreSqlServer server) : PostgreSqlDbClient_Setup(server)
{
	[Fact]
	public async Task Creates_Tables_That_Queries_Use__User_With_Role_Can_Sign_In()
	{
		// Arrange
		var (_, auth) = await SetupAsync();
		var email = $"{Rnd.Str}@example.com";
		var password = Rnd.Str;
		var roleName = Rnd.Str;

		// Act
		var userId = (await auth.User.CreateAsync(email, password)).Unwrap();
		var roleId = (await auth.Role.CreateAsync(roleName)).Unwrap();
		_ = (await auth.UserRole.CreateAsync(userId, roleId)).Unwrap();
		var valid = await auth.ValidateUserAsync(email, password);
		var user = (await auth.RetrieveUserAsync<UserModel, RoleModel>(email)).Unwrap();

		// Assert
		Assert.True(valid.Unwrap());
		Assert.Equal(userId, user.Id);
		var role = Assert.Single(user.Roles);
		Assert.Equal(roleId, role.Id);
		Assert.Equal(roleName, role.Name);
	}

	private static async Task<AuthRoleEntity> GetRoleAsync(AuthDataProvider auth, AuthRoleId id) =>
		(await auth.Role.RetrieveAsync<AuthRoleEntity>(id)).Unwrap();

	[Fact]
	public async Task Creates_Role_Version_Column__Role_Entity_Can_Be_Read_For_User()
	{
		// Arrange
		var (_, auth) = await SetupAsync();
		var roleName = Rnd.Str;
		var userId = (await auth.User.CreateAsync($"{Rnd.Str}@example.com", Rnd.Str)).Unwrap();
		var roleId = (await auth.Role.CreateAsync(roleName)).Unwrap();
		_ = (await auth.UserRole.CreateAsync(userId, roleId)).Unwrap();

		// Act
		var result = await auth.GetRolesForUserAsync<AuthRoleEntity>(userId);

		// Assert
		var role = Assert.Single(result.Unwrap());
		Assert.Equal(roleId, role.Id);
		Assert.Equal(roleName, role.Name);
		Assert.Equal(0, role.Version);
	}

	[Fact]
	public async Task Creates_Role_Version_Column__Updating_Role_Increases_Version_And_Rejects_Old_One()
	{
		// Arrange
		var (_, auth) = await SetupAsync();
		var roleId = (await auth.Role.CreateAsync(Rnd.Str)).Unwrap();
		var original = await GetRoleAsync(auth, roleId);
		var newName = Rnd.Str;

		// Act
		var updated = await auth.Role.UpdateAsync(original with { Name = newName });
		var updatedWithOldVersion = await auth.Role.UpdateAsync(original with { Name = Rnd.Str });

		// Assert
		Assert.True(updated.Unwrap());
		Assert.False(updatedWithOldVersion.IsTrue());
		var role = await GetRoleAsync(auth, roleId);
		Assert.Equal(newName, role.Name);
		Assert.Equal(1, role.Version);
	}

	[Fact]
	public async Task Creates_Role_Version_Column__Role_Can_Be_Deleted()
	{
		// Arrange
		var (_, auth) = await SetupAsync();
		var roleId = (await auth.Role.CreateAsync(Rnd.Str)).Unwrap();
		var role = await GetRoleAsync(auth, roleId);

		// Act
		var result = await auth.Role.DeleteAsync(role);

		// Assert
		Assert.True(result.Unwrap());
		_ = (await auth.Role.RetrieveAsync<AuthRoleEntity>(roleId)).AssertFailure();
	}

	public sealed record class RoleModel : AuthRoleModel;

	public sealed record class UserModel : AuthUserModel<RoleModel>;
}
