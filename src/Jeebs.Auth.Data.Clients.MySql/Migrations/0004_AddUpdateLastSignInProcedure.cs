// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using SimpleMigrations;

namespace Jeebs.Auth.Data.Clients.MySql.Migrations;

/// <summary>
/// Migration: Add update last sign in procedure
/// </summary>
[Migration(4, "Add update last user sign in procedure")]
public sealed class AddUpdateLastSignInProcedure : Migration
{
	/// <summary>
	/// Migrate up
	/// </summary>
	protected override void Up()
	{
		// Nothing uses the function, and MySQL with binary logging on (its default) refuses to create it - #794
	}

	/// <summary>
	/// Migrate down
	/// </summary>
	protected override void Down() => Execute($@"
		DROP FUNCTION IF EXISTS `{AuthDb.Schema}.{Procedures.UpdateUserLastSignIn}`
		;
	");
}
