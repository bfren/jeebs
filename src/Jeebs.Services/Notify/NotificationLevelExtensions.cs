// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Wrap.Logging;

namespace Jeebs.Services.Notify;

/// <summary>
/// <see cref="LogLevel"/> extension methods.
/// </summary>
public static class NotificationLevelExtensions
{
	/// <summary>
	/// Convert a <see cref="LogLevel"/> to a <see cref="NotificationLevel"/>.
	/// </summary>
	/// <param name="this"></param>
	public static NotificationLevel ToNotificationLevel(this LogLevel @this) =>
		@this switch
		{
			LogLevel.Warning =>
				NotificationLevel.Warning,

			LogLevel.Error =>
				NotificationLevel.Error,

			LogLevel.Fatal =>
				NotificationLevel.Error,

			_ =>
				NotificationLevel.Information
		};
}
