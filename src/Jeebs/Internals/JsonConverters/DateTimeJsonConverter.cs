// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jeebs.Internals.JsonConverters;

/// <summary>
/// JSON converter for <see cref="DateTime"/> objects.
/// </summary>
internal sealed class DateTimeJsonConverter : JsonConverter<DateTime>
{
	/// <summary>
	/// Read value as UTC DateTime - a value with no offset is treated as UTC, not server local time.
	/// </summary>
	/// <param name="reader">Utf8JsonReader.</param>
	/// <param name="typeToConvert">Type.</param>
	/// <param name="options">JsonSerializerOptions.</param>
	/// <returns>Parsed DateTime, or <see cref="DateTime.MinValue"/> if the value can't be parsed.</returns>
	public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
		M.ParseDateTimeOffset(reader.GetString(), CultureInfo.InvariantCulture).Match(
			fNone: () => DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc),
			fSome: x => x.UtcDateTime
		);

	/// <summary>
	/// Write value as a sortable ('s') formatted string, converted to UTC only if it is
	/// <see cref="DateTimeKind.Local"/>.
	/// </summary>
	/// <param name="writer">Utf8JsonWriter.</param>
	/// <param name="value">DateTime.</param>
	/// <param name="options">JsonSerializerOptions.</param>
	public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) =>
		// ToUniversalTime treats a date with no time zone, such as one from MySQL, as server local time - #757
		writer.WriteStringValue(
			(value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : value)
				.ToString("s", CultureInfo.InvariantCulture)
		);
}
