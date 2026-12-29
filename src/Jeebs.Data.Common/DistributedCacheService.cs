// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;
using Jeebs.Config.Db;
using Jeebs.Functions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

namespace Jeebs.Data.Common;

/// <inheritdoc/>
/// <param name="dbConfig">Database configuration.</param>
/// <param name="cache">The distributed cache instance.</param>
public sealed class DistributedCacheService(IOptions<DbConfig> dbConfig, IDistributedCache cache) : ICacheService
{
	/// <summary>
	/// Options for serialising parameters into the cache key.
	/// </summary>
	private static readonly JsonSerializerOptions KeyOptions =
		CreateKeyOptions(JsonF.CopyOptions());

	/// <summary>
	/// Options for storing values in the cache and reading them back.
	/// </summary>
	private static readonly JsonSerializerOptions ValueOptions =
		CreateValueOptions();

	/// <inheritdoc/>
	public Task<T> GetOrCreateAsync<T>(string query, object? param, Func<Task<T>> fetch) =>
		GetOrCreateAsync(query, param, fetch, TimeSpan.FromSeconds(dbConfig.Value.QueryCacheSeconds));

	/// <inheritdoc/>
	public async Task<T> GetOrCreateAsync<T>(string query, object? param, Func<Task<T>> fetch, TimeSpan relativeExpiration)
	{
		// If expiration is zero or negative, don't cache
		if (relativeExpiration <= TimeSpan.Zero)
		{
			return await fetch();
		}

		// Without the parameters in the key, queries with different values would share an entry
		if (JsonF.Serialise(param, KeyOptions) is not Ok<string>(var paramJson))
		{
			return await fetch();
		}

		// Check cache before fetching - the key includes the result type, because the same query can be
		// read into different types (e.g. WordPress attachments) and must not share an entry
		var key = $"{typeof(T).FullName}:{query}:{paramJson}";
		var cachedString = await cache.GetStringAsync(key);
		if (!string.IsNullOrEmpty(cachedString))
		{
			var cachedValue = JsonF.Deserialise<T>(cachedString, ValueOptions);
			if (cachedValue is Ok<T>(var x))
			{
				return x;
			}
		}

		// Not cached so fetch and store
		var value = await fetch();
		var json = JsonF.Serialise(value, ValueOptions).UnwrapOr(JsonF.Empty);
		await cache.SetStringAsync(key, json, new DistributedCacheEntryOptions
		{
			AbsoluteExpirationRelativeToNow = relativeExpiration
		});

		return value;
	}

	/// <summary>
	/// Change <paramref name="options"/> to write every value, even with <see cref="JsonIgnoreAttribute"/>, and dates
	/// exactly: the default converter changes dates to UTC and drops fractions of a second, so queries for two times
	/// in the same second would share an entry (#755).
	/// </summary>
	/// <param name="options">Options to change.</param>
	/// <returns><paramref name="options"/>, after the changes.</returns>
	internal static JsonSerializerOptions CreateKeyOptions(JsonSerializerOptions options)
	{
		// An app's own options may leave values out, but the key and the cached value need all of them
		options.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
		options.IgnoreReadOnlyFields = false;
		options.IgnoreReadOnlyProperties = false;

		options.Converters.Insert(0, JsonMetadataServices.DateTimeConverter);
		options.TypeInfoResolver = (options.TypeInfoResolver ?? new DefaultJsonTypeInfoResolver())
			.WithAddedModifier(IncludeIgnored);
		return options;

		// [JsonIgnore] is for JSON the app sends: without the property, a cached model would have its default value
		// instead of the one from the database, with no error (#791)
		static void IncludeIgnored(JsonTypeInfo type)
		{
			for (var i = 0; i < type.Properties.Count; i++)
			{
				var ignored = type.Properties[i];
				if (ignored.AttributeProvider is not PropertyInfo info
					|| info.GetCustomAttribute<JsonIgnoreAttribute>() is null or { Condition: JsonIgnoreCondition.Never })
				{
					continue;
				}

				// Use a new property, which has none of the attribute's settings
				var property = type.CreateJsonPropertyInfo(info.PropertyType, ignored.Name);
				property.CustomConverter = ignored.CustomConverter;
				property.Get = info.CanRead ? info.GetValue : null;
				property.Set = info.CanWrite ? info.SetValue : null;
				type.Properties[i] = property;
			}
		}
	}

	/// <summary>
	/// Create the options for keys, but add to the existing list when a property's list type has no parameterless
	/// constructor (e.g. the WordPress <c>TermList</c>), because the serialiser can't create a new one (#755).
	/// </summary>
	private static JsonSerializerOptions CreateValueOptions()
	{
		var options = CreateKeyOptions(JsonF.CopyOptions());
		options.TypeInfoResolver = options.TypeInfoResolver?.WithAddedModifier(PopulateLists);
		return options;

		// Setting PreferredObjectCreationHandling instead would do this for every property, which adds cached items
		// to a list's default ones, and changes default objects that are shared between models
		static void PopulateLists(JsonTypeInfo type)
		{
			foreach (var property in type.Properties)
			{
				if (property.Get is not { } get || !IsListWithoutParameterlessConstructor(property.PropertyType))
				{
					continue;
				}

				property.ObjectCreationHandling = JsonObjectCreationHandling.Populate;

				// Cached items would be added to any default ones, so fail, which runs the query again
				type.OnDeserializing += model =>
				{
					if (get(model) is ICollection { Count: > 0 })
					{
						throw new JsonException($"The default value of '{property.Name}' is not an empty list.");
					}
				};
			}
		}

		static bool IsListWithoutParameterlessConstructor(Type type) =>
			type.BaseType is { IsGenericType: true } baseType
			&& baseType.GetGenericTypeDefinition() == typeof(List<>)
			&& type.GetConstructor(Type.EmptyTypes) is null;
	}
}
