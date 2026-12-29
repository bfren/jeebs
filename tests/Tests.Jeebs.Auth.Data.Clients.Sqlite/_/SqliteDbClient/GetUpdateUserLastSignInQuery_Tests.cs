// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Ids;
using Jeebs.Auth.Data.Models;

namespace Jeebs.Auth.Data.Clients.Sqlite.SqliteDbClient_Tests;

public class GetUpdateUserLastSignInQuery_Tests : SqliteDbClient_Setup
{
	private async Task<(AuthDataProvider auth, AuthUserId id, string email, string password)> SetupUserAsync()
	{
		var (_, auth) = Setup();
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
		Assert.Equal(DateTimeOffset.UtcNow, after, TimeSpan.FromMinutes(1));
	}

	[Fact]
	public async Task Stores_Utc_With_Z()
	{
		// Arrange - without the Z, the time is read back as local time, which is only wrong away from UTC
		var (auth, id, _, _) = await SetupUserAsync();

		// Act
		_ = await auth.User.UpdateLastSignInAsync(id);

		// Assert
		var stored = await auth.Db.QuerySingleAsync<string>(
			"SELECT CAST(user_last_signed_in AS TEXT) FROM \"auth.user\"", null
		);
		Assert.Matches(@"^\d{4}-\d\d-\d\d \d\d:\d\d:\d\dZ$", stored.Unwrap());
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
		// Arrange - SQLite would store the date as text it can't read back if the password change wrote it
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
