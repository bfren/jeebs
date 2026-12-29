// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Logging;
using Jeebs.Mvc.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Jeebs.Mvc.MvcControllerExtensions_Tests;

public class ExecuteErrorAsync_Tests
{
	[Fact]
	public async Task No_View__Writes_Message_With_View_Name()
	{
		// Arrange
		using var body = new MemoryStream();
		using var services = new ServiceCollection().BuildServiceProvider();
		var http = new DefaultHttpContext { RequestServices = services };
		http.Response.Body = body;
		var controller = new TestController(Substitute.For<ILog>())
		{
			ControllerContext = new() { HttpContext = http }
		};

		// Act
		var result = await controller.ExecuteErrorAsync(new(Rnd.Str), StatusCodes.Status404NotFound);

		// Assert
		_ = Assert.IsType<EmptyResult>(result);
		Assert.Equal(StatusCodes.Status500InternalServerError, http.Response.StatusCode);
		Assert.Equal("Unable to find view 'Error404' or 'Default'.", System.Text.Encoding.UTF8.GetString(body.ToArray()));
	}

	private sealed class TestController(ILog log) : MvcController(log);
}
