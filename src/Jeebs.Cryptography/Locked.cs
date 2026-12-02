// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Text;
using Jeebs.Cryptography.Functions;
using Jeebs.Functions;
using Sodium;

namespace Jeebs.Cryptography;

/// <summary>
/// Contains contents that have been encrypted - see <see cref="EncryptedContents"/>.
/// </summary>
public abstract class Locked
{
	/// <summary>
	/// Gets the encrypted contents.
	/// </summary>
	public Maybe<byte[]> EncryptedContents { get; init; } =
		M.None;

	/// <summary>
	/// Gets the encryption salt (16 bytes, as required by Argon2).
	/// </summary>
	public byte[] Salt { get; init; }

	/// <summary>
	/// Gets the encryption nonce.
	/// </summary>
	public byte[] Nonce { get; init; }

	/// <summary>
	/// Create new Locked box with random salt and nonce.
	/// </summary>
	private protected Locked() =>
		(Salt, Nonce) = (SodiumCore.GetRandomBytes(16), SecretBox.GenerateNonce());
}

/// <inheritdoc/>
/// <typeparam name="T">Contents type.</typeparam>
public sealed class Locked<T> : Locked
{
	/// <summary>
	/// Required for JSON deserialisation.
	/// </summary>
	public Locked() { }

	/// <summary>
	/// Internal creation only.
	/// </summary>
	/// <param name="json">JSON-encoded contents to encrypt.</param>
	/// <param name="key">Encryption key.</param>
	internal Locked(string json, byte[] key) =>
		EncryptedContents = SecretBox.Create(json, Nonce, key);

	/// <summary>
	/// Internal creation only.
	/// </summary>
	/// <param name="json">JSON-encoded contents to encrypt.</param>
	/// <param name="key">Encryption key.</param>
	internal Locked(string json, string key) =>
		EncryptedContents = SecretBox.Create(json, Nonce, HashKey(key));

	/// <summary>
	/// Unlock this box and decrypt contents.
	/// </summary>
	/// <param name="key">Encryption Key.</param>
	/// <returns>Unlocked box.</returns>
	public Result<Lockable<T>> Unlock(byte[] key) =>
		CryptoF.Unlock(this, key);

	/// <summary>
	/// Unlock this box and decrypt contents.
	/// </summary>
	/// <param name="key">Encryption Key.</param>
	/// <returns>Unlocked box.</returns>
	public Result<Lockable<T>> Unlock(string key) =>
		CryptoF.Unlock(this, HashKey(key));

	/// <summary>
	/// Serialise this Locked box as JSON.
	/// </summary>
	/// <returns>JSON.</returns>
	public Result<string> Serialise() =>
		EncryptedContents.Match(
			fNone: () => JsonF.Empty,
			fSome: x => JsonF.Serialise(this)
		);

	private byte[] HashKey(string key) =>
		PasswordHash.ArgonHashBinary(Encoding.UTF8.GetBytes(key), Salt, PasswordHash.StrengthArgon.Interactive, Lockable.KeyLength);
}
