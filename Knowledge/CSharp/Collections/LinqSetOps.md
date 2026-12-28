# LINQ set operations and distinct
tags: LINQ, Distinct, Union, Intersect, Except, DistinctBy, set, unique
about: Remove duplicates and combine sequences like sets.
status: tested (compiled with csc /dotnet and run)
---
- `Distinct` removes duplicate values (uses the default equality comparer).
- `DistinctBy` ( .NET 6+) removes duplicates by a key you pick.
- `Union` = unique items from both. `Intersect` = items in both. `Except` = items in the first but not the second.
- These also use deferred execution.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var a = new[] { 1, 2, 2, 3 };
        var b = new[] { 3, 4, 4, 5 };

        Console.WriteLine(string.Join(", ", a.Distinct()));           // 1, 2, 3
        Console.WriteLine(string.Join(", ", a.Union(b)));             // 1, 2, 3, 4, 5
        Console.WriteLine(string.Join(", ", a.Intersect(b)));         // 3
        Console.WriteLine(string.Join(", ", a.Except(b)));            // 1, 2

        var people = new[]
        {
            new { Name = "Ada", City = "London" },
            new { Name = "Grace", City = "London" },
            new { Name = "Alan", City = "Cambridge" }
        };
        var cities = people.DistinctBy(p => p.City).Select(p => p.City);
        Console.WriteLine(string.Join(", ", cities));                 // London, Cambridge
    }
}
```
