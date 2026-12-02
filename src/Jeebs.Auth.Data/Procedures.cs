// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Auth.Data;

/// <summary>
/// Stored Procedure names
/// </summary>
public static class Procedures
{
	/// <summary>
	/// Gets the name of the procedure that updates a user's last sign in.
	/// </summary>
	public static string UpdateUserLastSignIn =>
		"update_user_last_sign_in";
}
