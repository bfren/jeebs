// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Models;

namespace Jeebs.Auth.Data.Clients.Sqlite.SqliteDbClient_Tests;

public class MigrateToLatest_Tests : SqliteDbClient_Setup
{
	[Fact]
	public async Task Creates_Tables_That_Queries_Use__User_With_Role_Can_Sign_In()
	{
		// Arrange
		var (_, auth) = Setup();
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

	public sealed record class RoleModel : AuthRoleModel;

	public sealed record class UserModel : AuthUserModel<RoleModel>;
}
