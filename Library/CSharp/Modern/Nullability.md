# Nullability and the null-conditional operator
tags: null, nullable, ?, ??, ?., null-conditional, null-coalescing, NullReferenceException, string?
about: How to handle "maybe no value" without crashing on null.
status: tested (compiled with csc /dotnet and run)
---
- Enable nullable reference types (`<Nullable>enable</Nullable>`) so the compiler warns you.
- `string?` can be null. `string` cannot (under nullable context).
- `?.` short-circuits: `player?.Name` is null if player is null.
- `??` gives a fallback: `name ?? "unknown"`.
- Check with `is null` or `== null`.

```csharp
#nullable enable
using System;

class Player
{
    public string Name { get; set; } = "";
    public Player? Friend { get; set; }
}

class Program
{
    static void Main()
    {
        Player? p = null;
        string label = p?.Name ?? "no one";
        Console.WriteLine(label);

        p = new Player { Name = "Ada", Friend = new Player { Name = "Grace" } };
        Console.WriteLine(p.Friend?.Name);          // Grace
        Console.WriteLine(p.Friend?.Friend?.Name);  // null
    }
}
```
