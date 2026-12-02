// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jeebs.Internals.JsonConverters;

/// <summary>
/// JSON converter for <see cref="DateTimeInt"/> objects.
/// </summary>
internal sealed class DateTimeIntJsonConverter : JsonConverter<DateTimeInt>
{
	public override bool HandleNull =>
		true;

	/// <summary>
	/// Read a yyyymmddHHMM string as a DateTimeInt.
	/// </summary>
	/// <param name="reader">Utf8JsonReader.</param>
	/// <param name="typeToConvert">Type.</param>
	/// <param name="options">JsonSerializerOptions.</param>
	/// <returns>Parsed DateTimeInt or <see cref="DateTimeInt.MinValue"/>.</returns>
	public override DateTimeInt Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
		// parse the yyyymmddHHMM string itself - parsing it as a number drops the leading zero of years before 1000
		DateTimeInt.TryParse(reader.GetString(), F.DefaultCulture, out var value) switch
		{
			true =>
				value,

			false =>
				DateTimeInt.MinValue
		};

	/// <summary>
	/// Write as a yyyymmddHHMM string.
	/// </summary>
	/// <param name="writer">Utf8JsonWriter.</param>
	/// <param name="value">DateTimeInt.</param>
	/// <param name="options">JsonSerializerOptions.</param>
	public override void Write(Utf8JsonWriter writer, DateTimeInt value, JsonSerializerOptions options) =>
		writer.WriteStringValue(value.ToString());
}
