// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth.Data.Tables;
using SimpleMigrations;

namespace Jeebs.Auth.Data.Clients.Sqlite.Migrations;

/// <summary>
/// Migration: Add role version column
/// </summary>
[Migration(6, "Add role version column")]
public sealed class AddRoleVersionColumn : Migration
{
	private static string Version =>
		new AuthRoleTable().Version;

	/// <summary>
	/// Migrate up
	/// </summary>
	protected override void Up() => Execute($@"
		ALTER TABLE ""{AuthDb.Schema}.{AuthRoleTable.TableName}""
			ADD COLUMN ""{Version}"" INTEGER NOT NULL DEFAULT 0
		;
	");

	/// <summary>
	/// Migrate down
	/// </summary>
	protected override void Down() => Execute($@"
		ALTER TABLE ""{AuthDb.Schema}.{AuthRoleTable.TableName}""
			DROP COLUMN ""{Version}""
		;
	");
}
