// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Threading.Tasks;
using Jeebs.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jeebs.Mvc.Controllers;

/// <summary>
/// Controller class.
/// </summary>
public abstract class MvcController : Controller
{
	/// <summary>
	/// Gets the ILog.
	/// </summary>
	public ILog Log { get; }

	/// <summary>
	/// Gets the current page number.
	/// </summary>
	public ulong Page =>
		M.ParseUInt64(Request.Query["p"]).Unwrap(() => 1UL);

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="log">ILog.</param>
	protected MvcController(ILog log) =>
		Log = log;

	/// <summary>
	/// Do something, process the result and return errors if necessary, or perform the success function.
	/// </summary>
	/// <typeparam name="T">Result value type.</typeparam>
	/// <param name="result">Result object.</param>
	/// <param name="success">Function to run when the result is successful.</param>
	protected Task<IActionResult> ProcessAsync<T>(Result<T> result, Func<T, Task<IActionResult>> success) =>
		result.MatchAsync(
			fOk: success,
			fFail: this.ExecuteErrorAsync
		);

	/// <summary>
	/// Do something, process the result and return errors if necessary, or perform the success function.
	/// </summary>
	/// <typeparam name="T">Result value type.</typeparam>
	/// <param name="result">Result object.</param>
	/// <param name="success">Function to run when the result is successful.</param>
	protected Task<IActionResult> ProcessAsync<T>(Result<T> result, Func<T, IActionResult> success) =>
		ProcessAsync(result, x => Task.FromResult(success(x)));

	/// <summary>
	/// Do something, process the result and return errors if necessary, or perform the success function.
	/// </summary>
	/// <typeparam name="T">Result value type.</typeparam>
	/// <param name="result">Result object.</param>
	/// <param name="success">Function to run when the result is successful.</param>
	protected Task<IActionResult> ProcessAsync<T>(Task<Result<T>> result, Func<T, IActionResult> success) =>
		result.MatchAsync(
			fOk: success,
			fFail: this.ExecuteErrorAsync
		);

	/// <summary>
	/// Do something, process the result and return errors if necessary, or perform the success function.
	/// </summary>
	/// <typeparam name="T">Result value type.</typeparam>
	/// <param name="result">Result object.</param>
	/// <param name="success">Function to run when the result is successful.</param>
	protected Task<IActionResult> ProcessAsync<T>(Task<Result<T>> result, Func<T, Task<IActionResult>> success) =>
		result.MatchAsync(
			fOk: success,
			fFail: this.ExecuteErrorAsync
		);

	/// <summary>
	/// Redirect to error page with HTTP status 500.
	/// </summary>
	protected static RedirectToActionResult RedirectToError() =>
		RedirectToError(StatusCodes.Status500InternalServerError);

	/// <summary>
	/// Redirect to error page.
	/// </summary>
	/// <param name="code">HTTP Status Code.</param>
	protected static RedirectToActionResult RedirectToError(int code) =>
		new(nameof(ErrorController.Handle), "Error", new { code });

	/// <summary>
	/// Return a 403 Forbidden result.
	/// </summary>
	protected StatusCodeResult NotAllowed() =>
		StatusCode(403);
}
