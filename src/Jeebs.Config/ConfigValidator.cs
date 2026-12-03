// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.IO;
using System.Text;
using NJsonSchema;

namespace Jeebs.Config;

/// <summary>
/// Jeebs configuration validator.
/// </summary>
public static class ConfigValidator
{
	/// <summary>
	/// Name of the embedded schema resource.
	/// </summary>
	internal const string SchemaResource =
		"2026-11.json";

	/// <summary>
	/// Validate a Jeebs config file against the schema.
	/// </summary>
	/// <param name="path">Absolute path to Jeebs configuration file.</param>
	/// <returns>True if the config file is valid - otherwise an exception is thrown.</returns>
	/// <exception cref="FileNotFoundException"/>
	/// <exception cref="ConfigSchemaValidationFailedException"/>
	public static bool Validate(string path)
	{
		// Make sure file exists
		if (!File.Exists(path))
		{
			throw new FileNotFoundException("Jeebs configuration file not found.", path);
		}

		// Read config file
		var config = File.ReadAllText(path);

		// Read schema file - NJsonSchema only loads schemas asynchronously, and this runs once at startup
		var schema = JsonSchema.FromJsonAsync(ReadSchema(SchemaResource)).GetAwaiter().GetResult();

		// Validate file using schema
		var errors = schema.Validate(config);
		if (errors.Count > 0)
		{
			var sb = new StringBuilder();
			_ = sb.AppendLine(F.DefaultCulture, $"Invalid Jeebs configuration file: {path}.");
			foreach (var item in errors)
			{
				_ = sb.AppendLine(item.ToString());
			}

			throw new ConfigSchemaValidationFailedException(sb.ToString());
		}

		return true;
	}

	/// <summary>
	/// Read an embedded schema resource.
	/// </summary>
	/// <param name="name">Name of the embedded resource.</param>
	/// <returns>The schema text.</returns>
	/// <exception cref="InvalidOperationException"/>
	internal static string ReadSchema(string name)
	{
		using var stream = typeof(ConfigValidator).Assembly.GetManifestResourceStream(name)
			?? throw new InvalidOperationException(string.Create(F.DefaultCulture, $"Embedded resource '{name}' not found."));
		using var reader = new StreamReader(stream);
		return reader.ReadToEnd();
	}
}
