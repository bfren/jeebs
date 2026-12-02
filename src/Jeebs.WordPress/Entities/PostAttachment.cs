// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Functions;

namespace Jeebs.WordPress.Entities;

/// <summary>
/// Post Attachment.
/// </summary>
public abstract record class PostAttachment : WpPostEntity, IPostAttachment
{
	/// <inheritdoc/>
	public string Description
	{
		get =>
			Excerpt;

		init =>
			Excerpt = value;
	}

	/// <inheritdoc/>
	public MetaDictionary Meta { get; init; } = [];

	/// <inheritdoc/>
	public string UrlPath { get; init; } = string.Empty;

	/// <inheritdoc/>
	/// <remarks>
	/// WordPress stores this as PHP, so it is converted to JSON once when set. A value that is already
	/// JSON (e.g. copied from another attachment's <see cref="Info"/>, or restored from a cache) is kept as it is.
	/// </remarks>
	public string Info
	{
		get;

		init =>
			field = value.TrimStart() is ['{' or '[', ..]
				? value
				: JsonF.Serialise(
					PhpF.Deserialise(value)
				)
				.Unwrap(
					_ => JsonF.Empty
				);
	} = JsonF.Empty;

	/// <inheritdoc/>
	public string GetFilePath(string wpUploadsPath) =>
		wpUploadsPath.EndWith('/') + UrlPath.TrimStart('/');
}
