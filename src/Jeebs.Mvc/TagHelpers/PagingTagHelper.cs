// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Net;
using Jeebs.Collections;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Jeebs.Mvc.TagHelpers;

/// <summary>
/// Paging TagHelper.
/// </summary>
[HtmlTargetElement("paging", TagStructure = TagStructure.WithoutEndTag)]
public sealed class PagingTagHelper : TagHelper
{
	/// <summary>
	/// Paging Values - normally returned from a PagedList.
	/// </summary>
	public IPagingValues Values { get; set; } = new PagingValues();

	/// <summary>
	/// Gets the base URL for paging links.
	/// </summary>
	public string Url { get; set; } = string.Empty;

	/// <summary>
	/// Gets the current query string (for passing to each page via the URL Query string).
	/// </summary>
	public string Query { get; set; } = string.Empty;

	/// <summary>
	/// Gets the query prefix (for passing to each page via the URL Query string).
	/// </summary>
	public string QueryPrefix { get; set; } = "q";

	/// <summary>
	/// Gets the wrapper HTML tag.
	/// </summary>
	public string WrapperHtmlTag { get; set; } = "div";

	/// <summary>
	/// Gets the wrapper CSS class.
	/// </summary>
	public string WrapperClass { get; set; } = "paging";

	/// <summary>
	/// Gets the link HTML tag.
	/// </summary>
	public string LinkHtmlTag { get; set; } = "span";

	/// <summary>
	/// Gets the active page CSS class.
	/// </summary>
	public string LinkOnClass { get; set; } = "on";

	/// <summary>
	/// Output paging values.
	/// </summary>
	/// <param name="context">TagHelperContext.</param>
	/// <param name="output">TagHelperOutput.</param>
	public override void Process(TagHelperContext context, TagHelperOutput output)
	{
		// If there aren't any results, don't display anything
		if (Values.Items == 0)
		{
			output.SuppressOutput();
			return;
		}

		// Return nothing for one page
		if (Values.Pages <= 1)
		{
			output.SuppressOutput();
			return;
		}

		// Build the href string, containing a placeholder to replace with the page number
		var href = WebUtility.HtmlEncode(Url) + "?p={0}";
		if (!string.IsNullOrEmpty(Query))
		{
			href += $"&amp;{Uri.EscapeDataString(QueryPrefix)}={Uri.EscapeDataString(Query)}";
		}

		// Create the wrapper
		output.TagName = WrapperHtmlTag;
		output.TagMode = TagMode.StartTagAndEndTag;
		output.Attributes.Add("class", WrapperClass);

		// 'First' link
		AddLink(1, "First");

		// 'Prev' link
		if (Values.Page > 1)
		{
			AddLink(Values.Page - 1, "Prev");
		}

		// Loop through all pages and add links
		for (double i = Values.LowerPage; i <= Values.UpperPage + 1; i++)
		{
			// Add previous 'Page of Pages' link
			if (i == Values.LowerPage && i > 1)
			{
				AddLink(i - 1, "<");
				AddLink(i, i.ToString(F.DefaultCulture));
				continue;
			}

			// Add next 'Page of Pages' link
			if (i == Values.UpperPage + 1 && i <= Values.Pages)
			{
				AddLink(i, ">");
				continue;
			}

			// The OR condition is in case we ever want to display the current page link differently
			if (i == Values.Page || i <= Values.Pages)
			{
				AddLink(i, i.ToString(F.DefaultCulture));
			}
		}

		// 'Next' link
		if (Values.Page < Values.Pages)
		{
			AddLink(Values.Page + 1, "Next");
		}

		// 'Last' link
		AddLink(Values.Pages, "Last");

		// Add a link to the output
		void AddLink(double page, string text)
		{
			// Get CSS class
			var css = page == Values.Page ? LinkOnClass : "";

			// Build link - we can't use TagBuilder as it encodes the URL which is already encoded
			var a = $"<{LinkHtmlTag} class=\"{css}\"><a href=\"{string.Format(F.DefaultCulture, href, page)}\">{text}</a></{LinkHtmlTag}>";

			// Add to the wrapper
			_ = output.Content.AppendHtml(a);
		}
	}
}
