// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Net;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Jeebs.Functions;
using Jeebs.Logging;
using Jeebs.Mvc.Enums;
using Jeebs.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Jeebs.Mvc;

/// <inheritdoc cref="IOp{T}"/>
public record class Op<T> : Op, IOp<T>
{
	/// <summary>
	/// Create with value.
	/// </summary>
	/// <param name="value">Result value.</param>
	public Op(Result<T> value) =>
		Result = value;

	/// <summary>
	/// Gets the result object.
	/// </summary>
	internal Result<T> Result { get; private init; }

	/// <summary>
	/// Gets whether the operation was a success - or, in the special case that <typeparamref name="T"/>
	/// is <see cref="bool"/> and <see cref="Result"/> is <see cref="Ok{T}"/>, that value.
	/// </summary>
	public override bool Success =>
		Result switch
		{
			Ok<bool> some =>
				some.Value,

			Ok<T> =>
				true,

			_ =>
				false
		};

	/// <summary>
	/// Alert message - if not set, a success alert when the operation succeeded, or an error alert built from
	/// the failure message. A failure with an exception gives a general error alert instead.
	/// </summary>
	/// <remarks>
	/// The message is sent to the browser, and the text of a failure with an exception can hold private details, such
	/// as the SQL of a failed query. <see cref="ExecuteResultAsync(ActionContext)"/> logs that failure in full.
	/// </remarks>
	public Alert Message
	{
		get => field switch
		{
			Alert message =>
				message,

			_ =>
				Result.Match(
					fOk: _ => Alert.Success(nameof(AlertType.Success)),
					fFail: f => Alert.Error(f.Exception switch
					{
						null =>
							F.Format(f.Message, f.Args),

						_ =>
							GeneralError
					})
				)
		};
		init;
	}

	/// <inheritdoc/>
	public T? Value =>
		Result.UnwrapOr(default!);

	/// <inheritdoc/>
	[JsonIgnore]
	public override int StatusCode
	{
		get =>
			statusCode.Match(
				fSome: x => x,
				fNone: () => Success switch
				{
					true =>
						(int)HttpStatusCode.OK,

					false =>
						(int)HttpStatusCode.InternalServerError
				}
			);

		init =>
			statusCode = value;
	}

	private Maybe<int> statusCode = M.None;

	/// <summary>
	/// Send the result as JSON. A failure with an exception is also logged, if <see cref="ILog{TContext}"/> is
	/// registered.
	/// </summary>
	/// <param name="context">Action context.</param>
	public override Task ExecuteResultAsync(ActionContext context)
	{
		var services = context.HttpContext.RequestServices;

		// Message hides the text of these failures, so the log is the only place to find it (#761)
		if (Result is Failure { Exception: not null } failure)
		{
			services.GetService<ILog<Op>>()?.Failure(failure);
		}

		// Create MVC JsonResult from this result's properties
		var jsonResult = new JsonResult(this, JsonF.CopyOptions())
		{
			ContentType = "application/json",
			StatusCode = StatusCode
		};

		// Get result executor
		var executor = services.GetRequiredService<IActionResultExecutor<JsonResult>>();

		// Execute JsonResult
		return executor.ExecuteAsync(context, jsonResult);
	}
}

/// <summary>
/// Easily create <see cref="Op{T}"/> objects.
/// </summary>
public abstract record class Op : IOp
{
	/// <summary>
	/// Shown instead of the text of a failure that has an exception.
	/// </summary>
	internal const string GeneralError =
		"Sorry, something went wrong.";

	/// <inheritdoc/>
	public abstract bool Success { get; }

	/// <inheritdoc/>
	public abstract int StatusCode { get; init; }

	/// <inheritdoc cref="ActionResult.ExecuteResultAsync(ActionContext)"/>
	public abstract Task ExecuteResultAsync(ActionContext context);

	#region Static Methods

	/// <summary>
	/// Create an error result with a message (and a <see langword="false"/> value).
	/// </summary>
	/// <param name="message">Error message.</param>
	public static Op Error(string message) =>
		new Op<bool>(false) { Message = Alert.Error(message) };

	/// <summary>
	/// Create an error result with a failure message - or a general message, if the failure has an exception.
	/// </summary>
	/// <param name="failure">Failure value.</param>
	public static Op Error(Failure failure) =>
		new Op<bool>(R.Fail(failure));

	/// <summary>
	/// Create with value.
	/// </summary>
	/// <typeparam name="T">Value type.</typeparam>
	/// <param name="value">Value.</param>
	public static Op Create<T>(T value) =>
		new Op<T>(value);

	/// <summary>
	/// Create with value.
	/// </summary>
	/// <typeparam name="T">Value type.</typeparam>
	/// <param name="value">Value.</param>
	public static Op Create<T>(Result<T> value) =>
		new Op<T>(value);

	/// <summary>
	/// Create with value and message.
	/// </summary>
	/// <typeparam name="T">Value type.</typeparam>
	/// <param name="value"></param>
	/// <param name="message"></param>
	public static Op Create<T>(T value, Alert message) =>
		new Op<T>(value) { Message = message };

	/// <summary>
	/// Create with value and message.
	/// </summary>
	/// <typeparam name="T">Value type.</typeparam>
	/// <param name="value"></param>
	/// <param name="message"></param>
	public static Op Create<T>(Result<T> value, Alert message) =>
		new Op<T>(value) { Message = message };

	#endregion Static Methods
}
