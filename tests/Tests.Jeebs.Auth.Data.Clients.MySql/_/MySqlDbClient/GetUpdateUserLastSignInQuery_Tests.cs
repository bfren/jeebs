// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Ids;
using Jeebs.Auth.Data.Models;
using Jeebs.Testing.Databases;

namespace Jeebs.Auth.Data.Clients.MySql.MySqlDbClient_Tests;

public class GetUpdateUserLastSignInQuery_Tests(MySqlServer server) : MySqlDbClient_Setup(server)
{
	private async Task<(AuthDataProvider auth, AuthUserId id, string email, string password)> SetupUserAsync()
	{
		var (_, auth) = await SetupAsync();
		var email = $"{Rnd.Str}@example.com";
		var password = Rnd.Str;
		var id = (await auth.User.CreateAsync(email, password)).Unwrap();

		return (auth, id, email, password);
	}

	private static async Task<DateTimeOffset?> GetLastSignedInAsync(AuthDataProvider auth, AuthUserId id) =>
		(await auth.User.RetrieveAsync<AuthUserEntity>(id)).Unwrap().LastSignedIn;

	[Fact]
	public async Task Sets_Last_Signed_In_To_Now()
	{
		// Arrange
		var (auth, id, _, _) = await SetupUserAsync();
		var before = await GetLastSignedInAsync(auth, id);

		// Act
		var result = await auth.User.UpdateLastSignInAsync(id);

		// Assert
		Assert.True(result.Unwrap());
		Assert.Null(before);
		var after = Assert.NotNull(await GetLastSignedInAsync(auth, id));
		// only the clock time, as it is saved in the server's time zone (UTC here) but read in the app's - #795
		Assert.Equal(DateTime.UtcNow, after.DateTime, TimeSpan.FromMinutes(1));
	}

	[Fact]
	public async Task User_Can_Sign_In_Again()
	{
		// Arrange
		var (auth, id, email, password) = await SetupUserAsync();

		// Act
		_ = await auth.User.UpdateLastSignInAsync(id);
		var result = await auth.ValidateUserAsync(email, password);

		// Assert
		Assert.True(result.Unwrap());
	}

	[Fact]
	public async Task Changing_Password_Keeps_Last_Signed_In__User_Can_Sign_In_Again()
	{
		// Arrange
		var (auth, id, email, password) = await SetupUserAsync();
		var newPassword = Rnd.Str;
		_ = await auth.User.UpdateLastSignInAsync(id);
		var before = await GetLastSignedInAsync(auth, id);

		// Act
		var changed = await auth.ChangeUserPasswordAsync(
			new AuthChangePasswordModel(id, 0, password, newPassword, newPassword)
		);
		var valid = await auth.ValidateUserAsync(email, newPassword);

		// Assert
		Assert.True(changed.Unwrap());
		Assert.True(valid.Unwrap());
		Assert.NotNull(before);
		Assert.Equal(before, await GetLastSignedInAsync(auth, id));
	}
}
