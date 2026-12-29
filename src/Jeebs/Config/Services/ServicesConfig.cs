// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;

namespace Jeebs.Config.Services;

/// <summary>
/// Third-party services configuration.
/// </summary>
public sealed partial record class ServicesConfig : IOptions<ServicesConfig>
{
	/// <summary>
	/// Path to this configuration section.
	/// </summary>
	public static readonly string Key = JeebsConfig.Key + ":services";

	/// <summary>
	/// Name of the HTTP client that sends webhook messages, which must have no loggers.
	/// </summary>
	/// <remarks>
	/// A webhook's address is a secret, and the default HTTP client loggers include it in their messages.
	/// </remarks>
	public const string WebhookHttpClient =
		// Not a generic name: an app's client with the same name would be merged with this one - #756
		"Jeebs.Services.Webhook";

	/// <summary>
	/// Gets the console configurations.
	/// </summary>
	public Dictionary<string, Console.ConsoleConfig> Console { get; init; } = [];

	/// <summary>
	/// Gets the Seq configurations.
	/// </summary>
	public Dictionary<string, Seq.SeqConfig> Seq { get; init; } = [];

	/// <summary>
	/// Gets the Slack configurations.
	/// </summary>
	public Dictionary<string, Slack.SlackConfig> Slack { get; init; } = [];

	/// <inheritdoc/>
	ServicesConfig IOptions<ServicesConfig>.Value =>
		this;

	/// <summary>
	/// Get a service configuration from the definition.
	/// </summary>
	/// <remarks>
	/// Definition must be in the format <c>service_type.service_name</c>
	/// </remarks>
	/// <param name="definition">Service definition - in format <c>service_type.service_name</c>.</param>
	/// <returns>Service configuration.</returns>
	public Result<IServiceConfig> GetServiceConfig(string definition) =>
		SplitDefinition(definition).Match(
			fNone: () => InvalidServiceDefinition(definition),
			fSome: x => x switch
			{
				("console", string name) =>
				   GetServiceConfig(c => c.Console, name).Map(c => (IServiceConfig)c),

				("seq", string name) =>
					GetServiceConfig(c => c.Seq, name).Map(c => (IServiceConfig)c),

				("slack", string name) =>
					GetServiceConfig(c => c.Slack, name).Map(c => (IServiceConfig)c),

				(string type, var _) =>
					ServiceTypeNotRecognised(type)
			}
		);

	/// <summary>
	/// Get a named service configuration.
	/// </summary>
	/// <typeparam name="T">Service Config type.</typeparam>
	/// <param name="getCollection">The service collection to use.</param>
	/// <param name="name">The name of the service to get.</param>
	/// <returns>Service configuration.</returns>
	public Result<T> GetServiceConfig<T>(Func<ServicesConfig, Dictionary<string, T>> getCollection, string name)
		where T : IServiceConfig, new() =>
		getCollection(this).GetValueOrNone(name).Match(
			fNone: () => ServiceNotFound(typeof(T).Name, name),
			fSome: x => x.IsValid switch
			{
				true =>
					R.Wrap(x),

				false =>
					ServiceDefinitionInvalid(typeof(T).Name, name)
			}
		);

	/// <summary>
	/// Split a service definition.
	/// </summary>
	/// <param name="definition">Service definition - in format <c>service_type.service_name</c>.</param>
	/// <returns>Definition tuple.</returns>
	public static Maybe<(string type, string name)> SplitDefinition(string? definition) =>
		string.IsNullOrWhiteSpace(definition) switch
		{
			false =>
				definition.Split('.') switch
				{
					var x when x.Length == 1 =>
						(x[0], string.Empty),

					var x when x.Length == 2 =>
						(x[0], x[1]),

					_ =>
						M.None
				},

			true =>
				M.None
		};

	[Failure("Invalid service definition: {Definition}.")]
	private static partial Failure InvalidServiceDefinition(string definition);

	[Failure("Service type '{Type}' is not recognised.")]
	private static partial Failure ServiceTypeNotRecognised(string type);

	[Failure("Unable to find {Type} service named '{Name}'.")]
	private static partial Failure ServiceNotFound(string type, string name);

	[Failure("Definition of {Type} service named '{Name}' is invalid.")]
	private static partial Failure ServiceDefinitionInvalid(string type, string name);
}
