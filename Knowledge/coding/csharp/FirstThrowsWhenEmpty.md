# First, Single, Max throw on an empty list
tags: first, firstordefault, single, max, sequence contains no elements, linq, empty list, null, orderby, invalidoperationexception
about: The LINQ calls that throw when nothing is there, and the ones that don't.
status: compiled and checked with .NET 10
---
```csharp
var tablet = settings.FirstOrDefault(s => s.Name == "tablet")?.Value ?? "";       // First would throw
var highest = prices.DefaultIfEmpty(0m).Max();                                    // Max alone would throw
var position = Array.IndexOf(ids, 5);                                             // -1 when missing
if (settings.FirstOrDefault(s => s.Name == "port") is { } port) Console.WriteLine(port.Value);
```

| Throws when empty | Doesn't |
|---|---|
| First, Last, Single | FirstOrDefault, LastOrDefault |
| Max, Min, Average (numbers) | DefaultIfEmpty(0).Max() |
| Dictionary[key] | TryGetValue, GetValueOrDefault |

- FirstOrDefault of an int list gives 0, which can be a real value. Use a nullable: `ids.Cast<int?>().FirstOrDefault()`.
- Single also throws with two matches. That is its point: use it where two would be a bug.
- "Nothing set" is the normal case for settings, not an error.
