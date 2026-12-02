// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Text.Json;
using System.Text.Json.Serialization;
using Jeebs.Internals.JsonConverters;
using Wrap.Json;

namespace Jeebs.Functions;

/// <summary>
/// JSON functions.
/// </summary>
public static partial class JsonF
{
	/// <summary>
	/// Gets the empty JSON string.
	/// </summary>
	public static string Empty { get; } = "{}";

	/// <summary>
	/// Default JsonSerializerOptions.
	/// </summary>
	public static JsonSerializerOptions Options { private get; set; }

	/// <summary>
	/// Define default settings and add standard converters.
	/// </summary>
	static JsonF()
	{
		Options = new JsonSerializerOptions
		{
			DefaultIgnoreCondition = JsonIgnoreCondition.Never,
			DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyNameCaseInsensitive = true,
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		};

		Options.Converters.AddWrapConverters();
		Options.Converters.Add(new DateTimeIntJsonConverter());
		Options.Converters.Add(new DateTimeJsonConverter());
		Options.Converters.Add(new EnumeratedJsonConverterFactory());
		Options.Converters.Add(new ImmutableListJsonConverterFactory());
		Options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
		Options.Converters.Add(new PagedListJsonConverterFactory());
	}
}
