// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Mvc.Auth.Models;

/// <summary>
/// Sign In Model.
/// </summary>
public sealed record class SignInModel
{
	/// <summary>
	/// Gets the email address.
	/// </summary>
	public string Email { get; init; } =
		string.Empty;

	/// <summary>
	/// Gets the password.
	/// </summary>
	public string Password { get; init; } =
		string.Empty;

	/// <summary>
	/// Gets whether to remember the user.
	/// </summary>
	public bool RememberMe { get; init; }
}
