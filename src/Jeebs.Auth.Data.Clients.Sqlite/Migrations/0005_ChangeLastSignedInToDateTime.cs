// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Tables;
using SimpleMigrations;

namespace Jeebs.Auth.Data.Clients.Sqlite.Migrations;

/// <summary>
/// Migration: Change last signed in column to DATETIME
/// </summary>
// SQLite returns a TEXT column as a string, which can't be read as a DateTimeOffset, and can't change a column's type.
// Dropping the column loses any time saved by v8 (the query failed in later versions), but the user's next sign in
// sets it again - #743
[Migration(5, "Change last signed in column to DATETIME")]
public sealed class ChangeLastSignedInToDateTime : Migration
{
	private static string LastSignedIn =>
		new AuthUserTable().LastSignedIn;

	/// <summary>
	/// Migrate up
	/// </summary>
	protected override void Up() => Execute($@"
		ALTER TABLE ""{AuthDb.Schema}.{AuthUserTable.TableName}""
			DROP COLUMN ""{LastSignedIn}""
		;
		ALTER TABLE ""{AuthDb.Schema}.{AuthUserTable.TableName}""
			ADD COLUMN ""{LastSignedIn}"" DATETIME
		;
	");

	/// <summary>
	/// Migrate down
	/// </summary>
	protected override void Down() => Execute($@"
		ALTER TABLE ""{AuthDb.Schema}.{AuthUserTable.TableName}""
			DROP COLUMN ""{LastSignedIn}""
		;
		ALTER TABLE ""{AuthDb.Schema}.{AuthUserTable.TableName}""
			ADD COLUMN ""{LastSignedIn}"" TEXT
		;
	");
}
