// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Net;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Jeebs.Mvc.TagHelpers.EmailTagHelper_Tests;

public class Process_Tests
{
	private static string? GetHref(string to, string subject)
	{
		var helper = new EmailTagHelper(Substitute.For<IUrlHelperFactory>(), HtmlEncoder.Default)
		{
			To = to,
			Subject = subject
		};
		var context = new TagHelperContext([], new Dictionary<object, object>(), Rnd.Str);
		var output = new TagHelperOutput("email", [], (_, _) =>
			Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

		helper.Process(context, output);

		// every character is an HTML entity, which the browser decodes before it follows the link
		return WebUtility.HtmlDecode(output.Attributes["href"].Value.ToString());
	}

	[Theory]
	[InlineData("Q&A", "Q%26A")]
	[InlineData("Hello there", "Hello%20there")]
	[InlineData("50% off #1?", "50%25%20off%20%231%3F")]
	public void With_Subject__Encodes_Subject_For_Url(string subject, string expected)
	{
		// Arrange
		var to = $"{Rnd.Str}@example.com";

		// Act
		var result = GetHref(to, subject);

		// Assert
		Assert.Equal($"mailto:{to}?Subject={expected}", result);
	}

	[Fact]
	public void Without_Subject__Links_To_Address_Only()
	{
		// Arrange
		var to = $"{Rnd.Str}@example.com";

		// Act
		var result = GetHref(to, string.Empty);

		// Assert
		Assert.Equal($"mailto:{to}", result);
	}
}
