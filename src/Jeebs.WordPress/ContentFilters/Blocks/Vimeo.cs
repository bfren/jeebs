// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Net;

namespace Jeebs.WordPress.ContentFilters.Blocks;

/// <summary>
/// Parse Vimeo blocks.
/// </summary>
internal static class Vimeo
{
	/// <summary>
	/// Parse embedded Vimeo videos.
	/// </summary>
	/// <param name="content">Post content.</param>
	internal static string Parse(string content) =>
		Embed.Parse(content, Embed.EmbedType.Video, Embed.Provider.Vimeo, (id, embed) =>
		{
			var url = WebUtility.HtmlEncode(embed.Url);
			return string.Format(F.DefaultCulture, "<div id=\"{0}\" class=\"hide video-vimeo\" data-url=\"{1}\">{2}</div>", id, url, url);
		});
}
