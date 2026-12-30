// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Tables;
using SimpleMigrations;

namespace Jeebs.Auth.Data.Clients.MySql.Migrations;

/// <summary>
/// Migration: Convert last signed in times to UTC
/// </summary>
// They were saved with NOW(), which is in the session's time zone. This uses the time zone of the session it runs in,
// so it is right only if the server's hasn't changed since they were saved - #795
[Migration(8, "Convert last signed in times to UTC")]
public sealed class ConvertLastSignedInToUtc : Migration
{
	private static string LastSignedIn =>
		new AuthUserTable().LastSignedIn;

	/// <summary>
	/// Migrate up
	/// </summary>
	protected override void Up() => Execute($@"
		UPDATE `{AuthDb.Schema}.{AuthUserTable.TableName}`
			SET `{LastSignedIn}` = CONVERT_TZ(`{LastSignedIn}`, @@session.time_zone, '+00:00')
			WHERE `{LastSignedIn}` IS NOT NULL
		;
	");

	/// <summary>
	/// Migrate down
	/// </summary>
	protected override void Down() => Execute($@"
		UPDATE `{AuthDb.Schema}.{AuthUserTable.TableName}`
			SET `{LastSignedIn}` = CONVERT_TZ(`{LastSignedIn}`, '+00:00', @@session.time_zone)
			WHERE `{LastSignedIn}` IS NOT NULL
		;
	");
}
