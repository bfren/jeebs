// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Functions;
using Microsoft.Extensions.Options;

namespace Jeebs.Config.Services.Seq;

/// <summary>
/// Seq configuration.
/// </summary>
public sealed record class SeqConfig : IOptions<SeqConfig>, IWebhookServiceConfig
{
	/// <inheritdoc/>
	public string Webhook =>
		$"{Server}/api/events/raw?clef";

	/// <summary>
	/// Gets the Seq server URI.
	/// </summary>
	public string Server { get; init; } = string.Empty;

	/// <summary>
	/// Gets the Seq server API key.
	/// </summary>
	public string ApiKey { get; init; } = string.Empty;

	/// <inheritdoc/>
	public bool IsValid =>
		!string.IsNullOrEmpty(Server)
		&& !string.IsNullOrEmpty(ApiKey)
		&& UriF.IsHttps(Webhook);

	/// <inheritdoc/>
	SeqConfig IOptions<SeqConfig>.Value =>
		this;
}
