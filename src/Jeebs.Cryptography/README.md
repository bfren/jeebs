# Jeebs.Cryptography

Encrypts objects, and hashes strings and passwords, using [libsodium](https://doc.libsodium.org) through Sodium.Core.

## Install

```bash
dotnet add package Jeebs.Cryptography --prerelease
```

## Passwords

Passwords are hashed with Argon2id. The salt and settings are part of the hash, so there is nothing else to store.

```csharp
using Jeebs.Cryptography;

var hash = "correct horse battery staple".HashPassword();

Console.WriteLine(hash.VerifyPassword("correct horse battery staple")); // True
Console.WriteLine(hash.VerifyPassword("wrong password"));               // False
```

After a successful sign-in, call `hash.PasswordNeedsRehash()`. If it returns `true`, the hash was made with older settings, so hash the password again and save it.

## Encryption

`Encrypt` turns any object that can be written as JSON into an encrypted string, and `Decrypt<T>` turns it back:

```csharp
using Jeebs.Cryptography;
using Wrap;
using Wrap.Extensions;
using Wrap.Linq;

var result =
	from encrypted in new[] { 1, 2, 3 }.Encrypt("a long passphrase")
	from decrypted in encrypted.Decrypt<int[]>("a long passphrase")
	select decrypted.Sum();

Console.WriteLine(result.UnwrapOr(0)); // 6
```

The key can be a passphrase or 32 bytes. `CryptoF.GeneratePassphrase()` and `CryptoF.GenerateKey()` create them. A passphrase is slower, because the key is worked out from it with Argon2 each time.

To keep the encrypted value as an object, use `Lock` and `Unlock`, which work with `Locked<T>`.

Both return a `Result<T>`, so a wrong key is a failure, not an exception. The exception is `Decrypt` without a type, which returns an empty string if it fails.

## Hashing

`Hash` returns a Base64 hash of a string, 64 bytes long unless you ask for another size from 16 to 64. It is fast and has no salt, so never use it for passwords.

```csharp
using Jeebs.Cryptography;
using Wrap.Extensions;

var checksum = "some text".Hash(32).UnwrapOr(string.Empty);
```

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Cryptography)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
