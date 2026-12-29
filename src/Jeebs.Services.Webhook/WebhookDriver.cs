// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Net.Http;
using Jeebs.Config;
using Jeebs.Config.Services;
using Jeebs.Functions;
using Jeebs.Services.Notify;
using Jeebs.Services.Webhook.Models;

namespace Jeebs.Services.Webhook;

/// <inheritdoc cref="IWebhookDriver{TConfig, TMessage}"/>
public abstract class WebhookDriver<TConfig, TMessage> : Driver<TConfig>, IWebhookDriver<TConfig, TMessage>
	where TConfig : IWebhookServiceConfig, new()
	where TMessage : notnull
{
	/// <summary>
	/// Gets the IHttpClientFactory.
	/// </summary>
	internal IHttpClientFactory Factory { get; }

	/// <summary>
	/// Create object.
	/// </summary>
	/// <param name="name">Service name.</param>
	/// <param name="args">WebhookDriverArgs.</param>
	protected WebhookDriver(string name, WebhookDriverArgs<TConfig> args) : base(name, args) =>
		Factory = args.Factory;

	#region Convert to Jeebs.Services.Webhook.Models.Message and Send

	/// <inheritdoc/>
	public void Send(string message) =>
		Send(new Message { Content = message, Level = NotificationLevel.Information });

	/// <inheritdoc/>
	public void Send(string message, NotificationLevel level) =>
		Send(new Message { Content = message, Level = level });

	/// <inheritdoc/>
	public virtual void Send(Failure failure)
	{
		// Convert to notification Message - exception details go in Content because drivers
		// (e.g. Slack) only send Content and Level
		var content = failure.Message.FormatWith(failure.Args);
		var message = new Message
		{
			Content = failure.Exception switch
			{
				{ } e =>
					$"{content}\n{e.GetType().Name}: {e.Message}",

				_ =>
					content
			},
			Level = failure.Level.ToNotificationLevel()
		};

		// Send message
		Send(message);
	}

	#endregion Convert to Jeebs.Services.Webhook.Models.Message and Send

	#region Convert to System.Net.Http.HttpRequestMessage and Send

	/// <inheritdoc/>
	public abstract void Send(IWebhookMessage message);

	/// <inheritdoc/>
	public virtual void Send(TMessage message)
	{
		// Build request message
		var request = new HttpRequestMessage(HttpMethod.Post, ServiceConfig.Webhook)
		{
			Content = new JsonHttpContent(message)
		};

		// Send request
		Send(request);
	}

	#endregion Convert to System.Net.Http.HttpRequestMessage and Send

	#region Actually Send

	/// <summary>
	/// Use <see cref="Factory"/> to send the message.
	/// </summary>
	/// <param name="request"></param>
	protected void Send(HttpRequestMessage request) =>
		ThreadF.FireAndForget(
			async () =>
			{
				// Don't log the request or response: both carry the webhook URL, which is a secret
				using var _ = request;
				var client = Factory.CreateClient(ServicesConfig.WebhookHttpClient);
				using var response = await client.SendAsync(request);
				if (!response.IsSuccessStatusCode)
				{
					Log.Wrn("Unable to send message: {StatusCode}.", (int)response.StatusCode);
				}
			},
			e => Log.Err(e, "Error sending message.")
		);

	#endregion Actually Send
}
