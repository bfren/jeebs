// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Threading.Tasks;
using Jeebs.Auth.Data;
using Jeebs.Mvc.Auth.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using static Jeebs.Mvc.Auth.Functions.AuthF;

namespace Jeebs.Mvc.Auth.Controllers;

/// <inheritdoc cref="AuthControllerBase"/>
public abstract class AuthController : AuthControllerBase
{
	/// <summary>
	/// Gets the AuthDataProvider.
	/// </summary>
	protected new AuthDataProvider Auth { get; private init; }

	/// <summary>
	/// Inject dependencies.
	/// </summary>
	/// <param name="auth">AuthDataProvider.</param>
	/// <param name="log">ILog.</param>
	protected AuthController(AuthDataProvider auth, Logging.ILog log) : base(auth, log) =>
		Auth = auth;
}

/// <summary>
/// Implement this controller to add support for user authentication.
/// </summary>
public abstract class AuthControllerBase : Mvc.Controllers.MvcController
{
	/// <summary>
	/// Gets the IAuthDataProvider.
	/// </summary>
	protected IAuthDataProvider Auth { get; private init; }

	/// <summary>
	/// Gets application-specific claims for an authenticated user.
	/// </summary>
	protected virtual GetClaims? GetClaims { get; }

	/// <summary>
	/// Gets where to redirect after a successful sign in.
	/// </summary>
	protected virtual Func<string?> SignInRedirect { get; init; }

	/// <summary>
	/// Gets where to redirect after a successful sign out.
	/// </summary>
	protected virtual Func<string?> SignOutRedirect { get; init; }

	/// <summary>
	/// Inject dependencies.
	/// </summary>
	/// <param name="auth">IAuthDataProvider.</param>
	/// <param name="log">ILog.</param>
	protected AuthControllerBase(IAuthDataProvider auth, Logging.ILog log) : base(log)
	{
		Auth = auth;
		SignInRedirect = () => Url.Action("Index", "Home");
		SignOutRedirect = () => Url.Action(nameof(SignIn), "Auth");
	}

	/// <summary>
	/// Display sign in page.
	/// </summary>
	public IActionResult SignIn() =>
		View(new SignInModel());

	/// <summary>
	/// Validate credentials and perform sign in.
	/// </summary>
	/// <param name="model">SignInModel.</param>
	[HttpPost, ValidateAntiForgeryToken]
	public virtual async Task<IActionResult> SignIn(SignInModel model)
	{
		// Do sign in
		var result = await DoSignInAsync(new(model, Auth, Log, Url, GetClaims,
			SignInAsync: user => CreateCookieAsync(HttpContext, user, model.RememberMe, SignInRedirect())
		));

		// Handle result
		if (result is AuthOp.TryAgain)
		{
			TempData.AddErrorAlert("Unknown email or password.");
			return View(model with { Password = string.Empty });
		}

		return result switch
		{
			AuthOp.SignedIn =>
				result,

			_ =>
				Denied(Request.GetDisplayUrl())
		};
	}

	/// <summary>
	/// Perform sign out - POST only so other sites cannot sign users out with a link or image.
	/// </summary>
	[HttpPost, ValidateAntiForgeryToken]
	public new async Task<IActionResult> SignOut()
	{
		// Do sign out
		var result = await DoSignOutAsync(new(
			AddInfoAlert: TempData.AddInfoAlert,
			RedirectUrl: SignOutRedirect,
			SignOutAsync: HttpContext.SignOutAsync
		));

		// Handle result
		return result switch
		{
			AuthOp.SignedOut =>
				result,

			_ =>
				Denied(Request.GetDisplayUrl())
		};
	}

	/// <summary>
	/// Show access denied page.
	/// </summary>
	/// <param name="accessUrl">URL that was accessed.</param>
	public IActionResult Denied(string? accessUrl) =>
		View(new DeniedModel(accessUrl));
}
