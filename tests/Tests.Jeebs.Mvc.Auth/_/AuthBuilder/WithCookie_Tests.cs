// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Globalization;
using System.Security.Claims;
using Jeebs.Auth.Data;
using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Ids;
using Jeebs.Config.Web.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using CT = Jeebs.Auth.Jwt.Constants.ClaimTypes;

namespace Jeebs.Mvc.Auth.AuthBuilder_Tests;

public class WithCookie_Tests
{
	private const string Scheme =
		CookieAuthenticationDefaults.AuthenticationScheme;

	private sealed record class Setup(
		CookieValidatePrincipalContext Context,
		IAuthUserRepository User,
		IAuthenticationService AuthService
	);

	/// <summary>
	/// Build the cookie options with <see cref="AuthBuilder"/>, and a validate principal context for a request
	/// whose services hold an <see cref="IAuthenticationService"/> and (if <paramref name="addProvider"/>)
	/// an <see cref="IAuthDataProvider"/>.
	/// </summary>
	private static Setup GetSetup(ClaimsPrincipal principal, bool addProvider)
	{
		// Cookie options as AuthBuilder configures them
		var services = new ServiceCollection();
		_ = new AuthBuilder(services, new AuthConfig { Enabled = true, Scheme = AuthScheme.Cookies });
		var options = services.BuildServiceProvider()
			.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
			.Get(Scheme);

		// Request services
		var user = Substitute.For<IAuthUserRepository>();
		var authService = Substitute.For<IAuthenticationService>();
		var requestServices = new ServiceCollection().AddSingleton(authService);
		if (addProvider)
		{
			var provider = Substitute.For<IAuthDataProvider>();
			_ = provider.User.Returns(user);
			_ = requestServices.AddSingleton(provider);
		}

		var httpContext = new DefaultHttpContext { RequestServices = requestServices.BuildServiceProvider() };
		var scheme = new AuthenticationScheme(Scheme, null, typeof(CookieAuthenticationHandler));
		var ticket = new AuthenticationTicket(principal, Scheme);
		var context = new CookieValidatePrincipalContext(httpContext, scheme, options, ticket);

		return new(context, user, authService);
	}

	private static ClaimsPrincipal GetPrincipal(AuthUserId id) =>
		new(new ClaimsIdentity([new Claim(CT.UserId, id.Value.ToString(CultureInfo.InvariantCulture))], Scheme));

	private static AuthUserEntity GetUser(AuthUserId id, bool isEnabled) =>
		new(id, Rnd.Str, Rnd.Str) { IsEnabled = isEnabled };

	private static Task Validate(Setup setup) =>
		setup.Context.Options.Events.OnValidatePrincipal(setup.Context);

	[Fact]
	public async Task No_User_Id__Keeps_Principal__Does_Not_Retrieve_User()
	{
		// Arrange
		var principal = new ClaimsPrincipal(new ClaimsIdentity([], Scheme));
		var setup = GetSetup(principal, true);

		// Act
		await Validate(setup);

		// Assert
		Assert.Same(principal, setup.Context.Principal);
		_ = await setup.User.DidNotReceiveWithAnyArgs().RetrieveAsync<AuthUserEntity>(default(AuthUserId)!);
		await setup.AuthService.DidNotReceiveWithAnyArgs().SignOutAsync(default!, default, default);
	}

	[Fact]
	public async Task No_Auth_Data_Provider__Keeps_Principal()
	{
		// Arrange
		var principal = GetPrincipal(IdGen.LongId<AuthUserId>());
		var setup = GetSetup(principal, false);

		// Act
		await Validate(setup);

		// Assert
		Assert.Same(principal, setup.Context.Principal);
		await setup.AuthService.DidNotReceiveWithAnyArgs().SignOutAsync(default!, default, default);
	}

	[Fact]
	public async Task User_Enabled__Keeps_Principal()
	{
		// Arrange
		var id = IdGen.LongId<AuthUserId>();
		var principal = GetPrincipal(id);
		var setup = GetSetup(principal, true);
		_ = setup.User.RetrieveAsync<AuthUserEntity>(id).Returns(GetUser(id, true));

		// Act
		await Validate(setup);

		// Assert
		Assert.Same(principal, setup.Context.Principal);
		_ = await setup.User.Received(1).RetrieveAsync<AuthUserEntity>(id);
		await setup.AuthService.DidNotReceiveWithAnyArgs().SignOutAsync(default!, default, default);
	}

	[Fact]
	public async Task User_Not_Enabled__Rejects_Principal__Signs_Out()
	{
		// Arrange
		var id = IdGen.LongId<AuthUserId>();
		var setup = GetSetup(GetPrincipal(id), true);
		_ = setup.User.RetrieveAsync<AuthUserEntity>(id).Returns(GetUser(id, false));

		// Act
		await Validate(setup);

		// Assert
		Assert.Null(setup.Context.Principal);
		await setup.AuthService.Received(1).SignOutAsync(setup.Context.HttpContext, Scheme, Arg.Any<AuthenticationProperties?>());
	}

	[Fact]
	public async Task Retrieve_User_Fails__Rejects_Principal__Signs_Out()
	{
		// Arrange
		var id = IdGen.LongId<AuthUserId>();
		var setup = GetSetup(GetPrincipal(id), true);
		_ = setup.User.RetrieveAsync<AuthUserEntity>(id).Returns(R.Fail<AuthUserEntity>(Rnd.Str));

		// Act
		await Validate(setup);

		// Assert
		Assert.Null(setup.Context.Principal);
		await setup.AuthService.Received(1).SignOutAsync(setup.Context.HttpContext, Scheme, Arg.Any<AuthenticationProperties?>());
	}
}
