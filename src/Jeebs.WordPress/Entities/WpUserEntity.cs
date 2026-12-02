// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;

namespace Jeebs.WordPress.Entities;

/// <summary>
/// User entity.
/// </summary>
public abstract record class WpUserEntity : WpUserEntityWithId
{
	/// <summary>
	/// Gets the username.
	/// </summary>
	public string Username { get; init; } = string.Empty;

	/// <summary>
	/// Gets the password.
	/// </summary>
	public string Password { get; init; } = string.Empty;

	/// <summary>
	/// Gets the slug.
	/// </summary>
	public string Slug { get; init; } = string.Empty;

	/// <summary>
	/// Gets the email.
	/// </summary>
	public string Email { get; init; } = string.Empty;

	/// <summary>
	/// Gets the URL.
	/// </summary>
	public string Url { get; init; } = string.Empty;

	/// <summary>
	/// Gets the RegisteredOn.
	/// </summary>
	public DateTime RegisteredOn { get; init; }

	/// <summary>
	/// Gets the ActivationKey.
	/// </summary>
	public string ActivationKey { get; init; } = string.Empty;

	/// <summary>
	/// Gets the status.
	/// </summary>
	public uint Status { get; init; }

	/// <summary>
	/// Gets the DisplayName.
	/// </summary>
	public string DisplayName { get; init; } = string.Empty;
}
