# Ids that never repeat
tags: unique id, duplicate id, guid, timestamp id, id collision, primary key, milliseconds, random id, merge
about: Why time plus a small random number isn't enough, and what is.
status: compiled and checked with .NET 10
---
Ten rows made in a loop get the same millisecond. With a random number of three digits two of them soon match, and a merge by id turns two records into one, without an error.

```csharp
static readonly object idGate = new();
static long lastId;

static long NewId()                                      // number, sorted by time
{
	lock (idGate)
	{
		var id = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 1000 + Random.Shared.Next(100, 999);
		if (id <= lastId) id = lastId + 1;                   // never the same, never backwards
		return lastId = id;
	}
}

static string NewKey() => Guid.NewGuid().ToString("N");  // text, unique on all machines
```

- Across several machines only a Guid is really safe. The number is unique within one program.
- JavaScript keeps whole numbers exact up to 9,007,199,254,740,991. These ids (16 digits) still fit; longer ones must be sent as text.
- Ids are not secrets. A link that must not be guessed needs RandomNumberGenerator.
