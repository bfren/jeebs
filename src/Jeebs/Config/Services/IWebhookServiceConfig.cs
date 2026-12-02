// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Config;

/// <summary>
/// Webhook service configuration interface.
/// </summary>
public interface IWebhookServiceConfig : IServiceConfig
{
	/// <summary>
	/// Gets the webhook URI.
	/// </summary>
	string Webhook { get; }
}
