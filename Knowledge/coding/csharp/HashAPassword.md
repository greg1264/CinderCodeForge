# Store a password or PIN
tags: password, pin, hash, pbkdf2, salt, rfc2898, login, fixedtimeequals, verify, sha256, security
about: Keep a salted, slow hash, never the password, and compare in fixed time.
status: compiled and checked with .NET 10
---
```csharp
const int Iterations = 600_000;

static string Hash(string password)
{
	var salt = RandomNumberGenerator.GetBytes(16);
	var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
	return $"pbkdf2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
}

static bool Verify(string password, string stored)
{
	var parts = stored.Split('$');
	if (parts.Length != 4 || parts[0] != "pbkdf2" || !int.TryParse(parts[1], out var iterations)) return false;
	var expected = Convert.FromBase64String(parts[3]);
	var actual = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(parts[2]), iterations, HashAlgorithmName.SHA256, expected.Length);
	return CryptographicOperations.FixedTimeEquals(actual, expected);
}
```

- The number of rounds is stored with the hash, so it can be raised later without breaking old ones.
- SHA256 alone is too fast: a graphics card tries billions of PINs per second.
- A 4 digit PIN has 10,000 values. The hash doesn't save it, only a limit on tries does (5 wrong, then wait).
- Don't accept a plain text value in the file "for old versions". Hash it at the first start and save.
- Session tokens and codes come from RandomNumberGenerator, not from Random.
