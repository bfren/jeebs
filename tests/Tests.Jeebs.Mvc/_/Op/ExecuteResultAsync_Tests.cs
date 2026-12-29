// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Logging;
using Jeebs.Mvc.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Jeebs.Mvc.Op_Tests;

public class ExecuteResultAsync_Tests
{
	[Fact]
	public async Task Calls_IActionResult_Executor_ExecuteAsync__With_Correct_Values()
	{
		// Arrange
		var executor = Substitute.For<IActionResultExecutor<JsonResult>>();
		var serviceProvider = Substitute.For<IServiceProvider>();
		serviceProvider.GetService(typeof(IActionResultExecutor<JsonResult>))
			.Returns(executor);
		var httpContext = Substitute.For<HttpContext>();
		httpContext.RequestServices
			.Returns(serviceProvider);
		var actionContext = new ActionContext { HttpContext = httpContext };
		var value = Rnd.Str;
		var statusCode = Rnd.Int;
		var jsonResult = Op.Create(value) with { StatusCode = statusCode };

		// Act
		await jsonResult.ExecuteResultAsync(actionContext);

		// Assert
		await executor.Received().ExecuteAsync(actionContext, Arg.Is<JsonResult>(x =>
			x.ContentType == "application/json"
			&& x.StatusCode == statusCode
			&& jsonResult.Equals(x.Value)
		));
	}

	private static (ActionContext, IActionResultExecutor<JsonResult>, ILog<Op>) Setup()
	{
		var executor = Substitute.For<IActionResultExecutor<JsonResult>>();
		var log = Substitute.For<ILog<Op>>();
		var serviceProvider = Substitute.For<IServiceProvider>();
		serviceProvider.GetService(typeof(IActionResultExecutor<JsonResult>))
			.Returns(executor);
		serviceProvider.GetService(typeof(ILog<Op>))
			.Returns(log);
		var httpContext = Substitute.For<HttpContext>();
		httpContext.RequestServices
			.Returns(serviceProvider);
		return (new ActionContext { HttpContext = httpContext }, executor, log);
	}

	[Fact]
	public async Task Failure_With_Exception__Logs_Failure()
	{
		// Arrange
		var (actionContext, executor, log) = Setup();
		var failure = R.Fail(new InvalidOperationException(Rnd.Str));
		var op = new Op<int>(failure);

		// Act
		await op.ExecuteResultAsync(actionContext);

		// Assert
		log.Received(1).Failure(failure);
		await executor.ReceivedWithAnyArgs(1).ExecuteAsync(default!, default!);
	}

	[Fact]
	public async Task Failure_With_Exception__Message_Set__Logs_Failure()
	{
		// Arrange
		var (actionContext, _, log) = Setup();
		var failure = R.Fail(new InvalidOperationException(Rnd.Str));
		var op = new Op<int>(failure) { Message = Alert.Error(Rnd.Str) };

		// Act
		await op.ExecuteResultAsync(actionContext);

		// Assert
		log.Received(1).Failure(failure);
	}

	[Fact]
	public async Task Failure_Without_Exception__Does_Not_Log()
	{
		// Arrange
		var (actionContext, _, log) = Setup();
		var op = new Op<int>(R.Fail(Rnd.Str));

		// Act
		await op.ExecuteResultAsync(actionContext);

		// Assert
		log.DidNotReceiveWithAnyArgs().Failure(default!);
	}

	[Fact]
	public async Task Failure_With_Exception__No_Log_Registered__Executes_Result()
	{
		// Arrange
		var (actionContext, executor, _) = Setup();
		actionContext.HttpContext.RequestServices.GetService(typeof(ILog<Op>))
			.Returns(null);
		var op = new Op<int>(R.Fail(new InvalidOperationException(Rnd.Str)));

		// Act
		await op.ExecuteResultAsync(actionContext);

		// Assert
		await executor.ReceivedWithAnyArgs(1).ExecuteAsync(default!, default!);
	}
}
