// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Services.Notify;

namespace Jeebs.Services.Webhook;

/// <summary>
/// Webhook message interface.
/// </summary>
public interface IWebhookMessage
{
	/// <summary>
	/// Gets the message content.
	/// </summary>
	string Content { get; init; }

	/// <summary>
	/// Gets the message level.
	/// </summary>
	NotificationLevel Level { get; init; }
}
