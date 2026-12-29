// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Jeebs.Auth.Jwt;
using Jeebs.Auth.Jwt.Constants;
using Jeebs.Auth.Jwt.Functions;
using Jeebs.Config.Web.Auth;
using Jeebs.Config.Web.Auth.Jwt;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Jeebs.Mvc.Auth.AuthBuilder_Tests;

public class WithJwt_Tests
{
	private const string Role = "Admin";

	private static JwtConfig GetConfig(bool encrypt = false) =>
		new()
		{
			SigningKey = JwtF.GenerateSigningKey(),
			EncryptingKey = encrypt ? JwtF.GenerateEncryptingKey() : null,
			Issuer = Rnd.Str,
			Audience = Rnd.Str
		};

	private static ClaimsIdentity GetIdentity(string role) =>
		new([new(System.Security.Claims.ClaimTypes.Role, role)], Rnd.Str);

	private static string GetToken(JwtConfig config, string role = Role) =>
		JwtF.CreateToken(config, new(GetIdentity(role))).Unwrap().Value;

	/// <summary>
	/// Send a request through the authentication and authorisation middleware, as <see cref="AuthBuilder"/>
	/// configures them, to an endpoint with <paramref name="attributes"/>.
	/// </summary>
	private static Task<HttpContext> SendAsync(
		JwtConfig config,
		string? authorizationHeader,
		params AuthorizeAttribute[] attributes
	) =>
		SendAsync(
			services => new AuthBuilder(
				services,
				new AuthConfig { Enabled = true, Scheme = AuthScheme.Jwt, Jwt = config }
			),
			authorizationHeader,
			null,
			attributes
		);

	/// <summary>
	/// Send a request to a site that uses cookies and also calls <see cref="AuthBuilder.WithJwt"/>.
	/// </summary>
	private static Task<HttpContext> SendToCookieSiteAsync(
		JwtConfig config,
		string? authorizationHeader,
		ClaimsIdentity? cookie,
		params AuthorizeAttribute[] attributes
	) =>
		SendAsync(
			services => new AuthBuilder(
				services,
				new AuthConfig { Enabled = true, Scheme = AuthScheme.Cookies, Jwt = config }
			).WithJwt(),
			authorizationHeader,
			cookie,
			attributes
		);

	private static async Task<HttpContext> SendAsync(
		Func<IServiceCollection, AuthBuilder> addAuth,
		string? authorizationHeader,
		ClaimsIdentity? cookie,
		AuthorizeAttribute[] attributes
	)
	{
		// Services
		var services = new ServiceCollection().AddLogging().AddRouting();
		_ = addAuth(services);
		await using var provider = services.BuildServiceProvider();
		await using var scope = provider.CreateAsyncScope();

		// Middleware
		var app = new ApplicationBuilder(provider);
		_ = app.UseAuthentication();
		_ = app.UseAuthorization();
		app.Run(http =>
		{
			http.Response.StatusCode = StatusCodes.Status200OK;
			return Task.CompletedTask;
		});

		// Request - starts with a status the middleware never sets, so a 200 means the endpoint was reached
		var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
		context.Response.StatusCode = StatusCodes.Status418ImATeapot;
		context.SetEndpoint(new Endpoint(null, new EndpointMetadataCollection([.. attributes]), null));
		if (authorizationHeader is not null)
		{
			context.Request.Headers.Authorization = authorizationHeader;
		}

		// Sign in with a separate request, and send its cookie with this one - it needs its own scope,
		// as the cookie handler is kept for the whole scope and stays tied to the first request it is used for
		if (cookie is not null)
		{
			await using var signInScope = provider.CreateAsyncScope();
			var signIn = new DefaultHttpContext { RequestServices = signInScope.ServiceProvider };
			await signIn.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new(cookie));
			context.Request.Headers.Cookie = signIn.Response.Headers.SetCookie.ToString().Split(';')[0];
		}

		await app.Build()(context);
		return context;
	}

	/// <summary>
	/// The ways of protecting an action: any user, users with <see cref="Role"/>, and both together.
	/// </summary>
	public static TheoryData<string?[]> Attributes() =>
		[
			new string?[] { null },
			new string?[] { Role },
			new string?[] { null, Role }
		];

	private static AuthorizeAttribute[] GetAttributes(string?[] roles) =>
		[.. roles.Select(x => new AuthorizeAttribute { Roles = x })];

	[Theory]
	[MemberData(nameof(Attributes))]
	public async Task Valid_Token__User_Has_Role__Returns_200(string?[] roles)
	{
		// Arrange
		var config = GetConfig();

		// Act
		var result = await SendAsync(config, $"Bearer {GetToken(config)}", GetAttributes(roles));

		// Assert
		Assert.Equal(StatusCodes.Status200OK, result.Response.StatusCode);
		Assert.True(result.User.IsInRole(Role));
	}

	[Theory]
	[MemberData(nameof(Attributes))]
	public async Task Encrypted_Token__User_Has_Role__Returns_200(string?[] roles)
	{
		// Arrange
		var config = GetConfig(encrypt: true);

		// Act
		var result = await SendAsync(config, $"Bearer {GetToken(config)}", GetAttributes(roles));

		// Assert
		Assert.Equal(StatusCodes.Status200OK, result.Response.StatusCode);
	}

	[Fact]
	public async Task Valid_Token__User_Does_Not_Have_Role__Returns_403()
	{
		// Arrange
		var config = GetConfig();
		var token = GetToken(config, role: Rnd.Str);

		// Act
		var result = await SendAsync(config, $"Bearer {token}", GetAttributes([Role]));

		// Assert
		Assert.Equal(StatusCodes.Status403Forbidden, result.Response.StatusCode);
	}

	[Theory]
	[MemberData(nameof(Attributes))]
	public async Task No_Token__Returns_401(string?[] roles)
	{
		// Arrange

		// Act
		var result = await SendAsync(GetConfig(), null, GetAttributes(roles));

		// Assert
		Assert.Equal(StatusCodes.Status401Unauthorized, result.Response.StatusCode);
	}

	[Theory]
	[MemberData(nameof(Attributes))]
	public async Task Expired_Token__Returns_401(string?[] roles)
	{
		// Arrange
		var config = GetConfig();
		var now = DateTime.UtcNow;
		var token = new JwtSecurityTokenHandler().CreateEncodedJwt(
			issuer: config.Issuer,
			audience: config.Audience,
			subject: GetIdentity(Role),
			notBefore: now.AddHours(-2),
			expires: now.AddHours(-1),
			issuedAt: now.AddHours(-2),
			signingCredentials: new SigningCredentials(config.GetSigningKey(), JwtSecurity.SigningAlgorithm)
		);

		// Act
		var result = await SendAsync(config, $"Bearer {token}", GetAttributes(roles));

		// Assert
		Assert.Equal(StatusCodes.Status401Unauthorized, result.Response.StatusCode);
	}

	[Theory]
	[MemberData(nameof(Attributes))]
	public async Task Cookie_Site__Signed_In_With_Cookie__Returns_200(string?[] roles)
	{
		// Arrange

		// Act
		var result = await SendToCookieSiteAsync(GetConfig(), null, GetIdentity(Role), GetAttributes(roles));

		// Assert
		// If WithJwt() changed the default policy, [Authorize] would only accept tokens - #760
		Assert.Equal(StatusCodes.Status200OK, result.Response.StatusCode);
	}

	[Fact]
	public async Task Cookie_Site__Not_Signed_In__Redirects_To_Sign_In()
	{
		// Arrange

		// Act
		var result = await SendToCookieSiteAsync(GetConfig(), null, null, GetAttributes([null]));

		// Assert
		Assert.Equal(StatusCodes.Status302Found, result.Response.StatusCode);
		Assert.Contains("/auth/signin", result.Response.Headers.Location.ToString(), StringComparison.Ordinal);
	}

	[Fact]
	public async Task Cookie_Site__Token_Policy__Valid_Token__Returns_200()
	{
		// Arrange
		var config = GetConfig();
		var header = $"Bearer {GetToken(config)}";

		// Act
		var result = await SendToCookieSiteAsync(config, header, null, new AuthorizeAttribute("Token"));

		// Assert
		Assert.Equal(StatusCodes.Status200OK, result.Response.StatusCode);
	}

	[Fact]
	public async Task Cookie_Site__Token_Policy__Signed_In_With_Cookie__Returns_401()
	{
		// Arrange

		// Act
		var result = await SendToCookieSiteAsync(
			GetConfig(), null, GetIdentity(Role), new AuthorizeAttribute("Token")
		);

		// Assert
		Assert.Equal(StatusCodes.Status401Unauthorized, result.Response.StatusCode);
	}

	/// <summary>
	/// Each of the settings a token must match.
	/// </summary>
	public static TheoryData<string> Settings() =>
		[
			nameof(JwtConfig.SigningKey),
			nameof(JwtConfig.Issuer),
			nameof(JwtConfig.Audience)
		];

	[Theory]
	[MemberData(nameof(Settings))]
	public async Task Token_Made_With_Different_Setting__Returns_401(string setting)
	{
		// Arrange
		var config = GetConfig();
		var other = setting switch
		{
			nameof(JwtConfig.SigningKey) =>
				config with { SigningKey = JwtF.GenerateSigningKey() },

			nameof(JwtConfig.Issuer) =>
				config with { Issuer = Rnd.Str },

			_ =>
				config with { Audience = Rnd.Str }
		};

		// Act
		var result = await SendAsync(config, $"Bearer {GetToken(other)}", GetAttributes([null]));

		// Assert
		Assert.Equal(StatusCodes.Status401Unauthorized, result.Response.StatusCode);
	}

	[Fact]
	public void Empty_Encrypting_Key__Throws_InvalidJwtConfigurationException()
	{
		// Arrange
		var config = GetConfig() with { EncryptingKey = string.Empty };

		// Act
		var result = Record.Exception(() =>
			new AuthBuilder(new ServiceCollection(), new() { Enabled = true, Scheme = AuthScheme.Jwt, Jwt = config })
		);

		// Assert
		// If the app started, every request would fail, as the key can't be used - #744
		_ = Assert.IsType<InvalidJwtConfigurationException>(result);
	}
}
