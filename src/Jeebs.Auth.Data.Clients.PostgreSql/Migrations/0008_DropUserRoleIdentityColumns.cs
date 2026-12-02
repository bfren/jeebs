// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using Jeebs.Auth.Data.Tables;
using SimpleMigrations;

namespace Jeebs.Auth.Data.Clients.PostgreSql.Migrations;

/// <summary>
/// Migration: Drop identity from user role user ID and role ID columns - migration 4 made them
/// GENERATED ALWAYS AS IDENTITY, so a user role could not be inserted with the IDs it links
/// </summary>
[Migration(8, "Drop identity from user role user ID and role ID columns")]
public sealed class DropUserRoleIdentityColumns : Migration
{
	private string Col(Func<AuthUserRoleTable, string> selector) =>
		selector(new());

	/// <summary>
	/// Migrate up
	/// </summary>
	protected override void Up() => Execute($@"
		ALTER TABLE {AuthDb.Schema}.{AuthUserRoleTable.TableName}
			ALTER COLUMN {Col(ur => ur.UserId)} DROP IDENTITY IF EXISTS,
			ALTER COLUMN {Col(ur => ur.RoleId)} DROP IDENTITY IF EXISTS
		;
	");

	/// <summary>
	/// Migrate down
	/// </summary>
	protected override void Down() => Execute($@"
		ALTER TABLE {AuthDb.Schema}.{AuthUserRoleTable.TableName}
			ALTER COLUMN {Col(ur => ur.UserId)} ADD GENERATED ALWAYS AS IDENTITY,
			ALTER COLUMN {Col(ur => ur.RoleId)} ADD GENERATED ALWAYS AS IDENTITY
		;
	");
}
