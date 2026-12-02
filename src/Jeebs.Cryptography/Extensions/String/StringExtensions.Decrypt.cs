// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Functions;

namespace Jeebs.Cryptography;

public static partial class StringExtensions
{
	/// <summary>
	/// Decrypt a string using the specified key.
	/// </summary>
	/// <typeparam name="T">Type of object being encrypted.</typeparam>
	/// <param name="this">JSON-serialised Box.</param>
	/// <param name="key">Encryption Key (must be 32 bytes).</param>
	/// <returns>Decrypted object.</returns>
	public static Result<T> Decrypt<T>(this string @this, byte[] key) =>
		from l in JsonF.Deserialise<Locked<T>>(@this)
		from c in l.Unlock(key)
		select c.Value;

	/// <summary>
	/// Decrypt a string using the specified key.
	/// </summary>
	/// <typeparam name="T">Type of object being encrypted.</typeparam>
	/// <param name="this">JSON-serialised Box.</param>
	/// <param name="key">Encryption Key.</param>
	/// <returns>Decrypted object.</returns>
	public static Result<T> Decrypt<T>(this string @this, string key) =>
		from l in JsonF.Deserialise<Locked<T>>(@this)
		from c in l.Unlock(key)
		select c.Value;

	/// <summary>
	/// Decrypt a string using the specified key.
	/// </summary>
	/// <param name="this">JSON-serialised Box.</param>
	/// <param name="key">Encryption Key (must be 32 bytes).</param>
	/// <returns>Decrypted string, or an empty string if decryption fails.</returns>
	public static string Decrypt(this string @this, byte[] key) =>
		Decrypt<string>(@this, key).UnwrapOrElse(_ => string.Empty);

	/// <summary>
	/// Decrypt a string using the specified key.
	/// </summary>
	/// <param name="this">JSON-serialised Box.</param>
	/// <param name="key">Encryption Key.</param>
	/// <returns>Decrypted string, or an empty string if decryption fails.</returns>
	public static string Decrypt(this string @this, string key) =>
		Decrypt<string>(@this, key).UnwrapOrElse(_ => string.Empty);
}
