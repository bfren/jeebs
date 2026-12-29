// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Auth;
using Jeebs.Auth.Data;
using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Ids;
using Jeebs.Auth.Jwt;
using Jeebs.Config.Web.Auth;
using Jeebs.Config.Web.Auth.Jwt;
using Jeebs.Data.Common;
using Jeebs.Mvc.Auth.Exceptions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using CT = Jeebs.Auth.Jwt.Constants.ClaimTypes;

namespace Jeebs.Mvc.Auth;

/// <summary>
/// Fluently configure authentication and authorisation.
/// </summary>
public sealed class AuthBuilder
{
	private readonly IServiceCollection services;

	private readonly AuthenticationBuilder builder;

	private readonly AuthConfig config;

	private bool dataAdded;

	/// <summary>
	/// Inject dependencies.
	/// </summary>
	/// <param name="services">IServiceCollection.</param>
	/// <param name="config">AuthConfig.</param>
	public AuthBuilder(IServiceCollection services, AuthConfig config)
	{
		(this.services, this.config) = (services, config);

		// If auth is not enabled throw an exception
		if (!config.Enabled)
		{
			throw new AuthNotEnabledException("You must configure auth in the Jeebs config file.");
		}

		// Set default authentication scheme
		builder = services.AddAuthentication(config.Scheme switch
		{
			AuthScheme.Cookies =>
				CookieAuthenticationDefaults.AuthenticationScheme,

			AuthScheme.Jwt =>
				JwtBearerDefaults.AuthenticationScheme,

			_ =>
				throw new UnsupportedAuthSchemeException(config.Scheme?.ToString() ?? "unknown")
		});

		// Add cookie
		if (config.Scheme == AuthScheme.Cookies)
		{
			_ = WithCookie();
		}

		// Add JWT
		else if (config.Scheme == AuthScheme.Jwt)
		{
			_ = WithJwt();
		}
	}

	/// <summary>
	/// Enable cookie authentication and authorisation.
	/// </summary>
	/// <returns>AuthBuilder.</returns>
	public AuthBuilder WithCookie()
	{
		_ = builder.AddCookie(opt =>
		{
			// Set paths
			opt.LoginPath = new PathString(config.LoginPath ?? "/auth/signin");
			opt.AccessDeniedPath = new PathString(config.AccessDeniedPath ?? "/auth/denied");

			// Reject previously valid and logged in users who are now deleted or disabled, or whose super
			// permission has changed. Role changes wait for the next sign-in: checking them needs another query
			// on every request - #760
			// A password change doesn't end the user's other sessions: Version can't be used to detect one, as it
			// changes on every update (e.g. a rehash or a new name), so it would need a security stamp column.
			// That isn't worth adding, as auth is to be replaced by OAuth / OIDC - #688
			opt.Events.OnValidatePrincipal = async ctx =>
			{
				// Get current user ID (if set)
				if (ctx.Principal is not { } principal || principal.GetUserId() is not Some<AuthUserId>(var id))
				{
					return;
				}

				// Get auth data provider (if registered)
				var dp = ctx.HttpContext.RequestServices.GetService<IAuthDataProvider>();
				if (dp is null)
				{
					return;
				}

				// Not principal.IsSuper(), which is false if the app's GetClaims has added the claim a second time
				var cookieIsSuper = principal.HasClaim(c => c.Type == CT.IsSuper);

				// Get user and reject if they do not exist, have been disabled, or no longer match the cookie
				var user = await dp.User.RetrieveAsync<AuthUserEntity>(id);
				if (!user.IsOkAnd(x => x.IsEnabled && x.IsSuper == cookieIsSuper))
				{
					ctx.RejectPrincipal();
					await ctx.HttpContext.SignOutAsync(ctx.Scheme.Name);
				}
			};
		});

		return this;
	}

	/// <summary>
	/// Enable JSON Web Token authentication and authorisation.
	/// </summary>
	/// <remarks>
	/// Adds a policy called <c>Token</c>, which only accepts tokens. It is also the default policy, used by a plain
	/// <c>[Authorize]</c>, but only if the configured scheme is <see cref="AuthScheme.Jwt"/>.
	/// </remarks>
	/// <exception cref="InvalidJwtConfigurationException"></exception>
	/// <returns>AuthBuilder.</returns>
	public AuthBuilder WithJwt()
	{
		// Ensure JWT configuration is valid
		if (!config.Jwt.IsValid)
		{
			throw new InvalidJwtConfigurationException();
		}

		// Add services
		_ = services.AddScoped<IAuthJwtProvider, AuthJwtProvider>();

		// Add authorisation policy
		_ = services.AddAuthorization(opt =>
		{
			var policy = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme)
				.RequireAuthenticatedUser()
				.Build();

			opt.AddPolicy("Token", policy);

			// If the site uses cookies, [Authorize] must keep accepting them - #760
			if (config.Scheme == AuthScheme.Jwt)
			{
				opt.DefaultPolicy = policy;
			}

			opt.InvokeHandlersAfterFailure = false;
		});

		// Add bearer token - without these settings no token is valid, so role checks always answer 401 - #744
		_ = builder.AddJwtBearer(opt => opt.TokenValidationParameters = config.Jwt.GetTokenValidationParameters());

		// Return builder
		return this;
	}

	/// <inheritdoc cref="WithData{TDbClient, TAdapter, TTypeMapper}(bool)"/>
	public AuthBuilder WithData<TDbClient, TAdapter>(bool useAuthDbClientAsMain)
		where TDbClient : class, IAuthDbClient
		where TAdapter : class, IAdapter
	{
		// Only allow WithData to be called once
		if (dataAdded)
		{
			throw new AuthDataAlreadyAddedException();
		}
		dataAdded = true;

		// Add services
		_ = services.AddAuthData<TDbClient>(useAuthDbClientAsMain);
		_ = services.AddTransient<TAdapter>();
		_ = services.AddTransient<IAdapter>(provider => provider.GetRequiredService<TAdapter>());

		// Return builder
		return this;
	}

	/// <summary>
	/// Enable custom data authentication and authorisation.
	/// </summary>
	/// <typeparam name="TDbClient">IAuthDbClient type.</typeparam>
	/// <typeparam name="TAdapter">IAdapter type.</typeparam>
	/// <typeparam name="TTypeMapper">ITypeMapper type.</typeparam>
	/// <param name="useAuthDbClientAsMain">If true, <typeparamref name="TDbClient"/> will be registered as <see cref="IDbClient"/>.</param>
	/// <exception cref="AuthDataAlreadyAddedException"></exception>
	/// <returns>AuthBuilder.</returns>
	public AuthBuilder WithData<TDbClient, TAdapter, TTypeMapper>(bool useAuthDbClientAsMain)
		where TDbClient : class, IAuthDbClient
		where TAdapter : class, IAdapter
		where TTypeMapper : class, ITypeMapper
	{
		// Add main services
		_ = WithData<TDbClient, TAdapter>(useAuthDbClientAsMain);

		// Add type mapper
		_ = services.AddTransient<TTypeMapper>();
		_ = services.AddTransient<ITypeMapper>(provider => provider.GetRequiredService<TTypeMapper>());

		// Return builder
		return this;
	}
}
