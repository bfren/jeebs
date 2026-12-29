// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using SimpleMigrations;

namespace Jeebs.Auth.Data.Clients.MySql.Migrations;

/// <summary>
/// Migration: Drop update last sign in procedure
/// </summary>
[Migration(5, "Drop update last user sign in procedure")]
public sealed class DropUpdateLastSignInProcedure : Migration
{
	/// <summary>
	/// Migrate up
	/// </summary>
	// IF EXISTS, because only databases created before #794 have it
	protected override void Up() => Execute($@"
		DROP FUNCTION IF EXISTS `{AuthDb.Schema}.{Procedures.UpdateUserLastSignIn}`
		;
	");

	/// <summary>
	/// Migrate down
	/// </summary>
	protected override void Down()
	{
		// The function is no longer created - see AddUpdateLastSignInProcedure
	}
}
