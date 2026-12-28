# Lists, dictionaries, and LINQ basics
tags: List, Dictionary, LINQ, Where, Select, FirstOrDefault, Add, Count, foreach, collection
about: The everyday collections and the one-line queries that replace loops.
status: tested (compiled with csc /dotnet and run)
---
- `List<T>` is the dynamic array. Use `.Add`, `.Remove`, `.Count`.
- `Dictionary<TKey, TValue>` is the hash map. Use `.TryGetValue` instead of `[]` when the key might be missing.
- LINQ (`using System.Linq;`) lets you filter and project without writing the loop.
- `FirstOrDefault` returns `default` (null for classes) when nothing matches.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var scores = new List<int> { 10, 85, 42, 99, 7 };
        scores.Add(60);

        var high = scores.Where(s => s >= 50).OrderByDescending(s => s).ToList();
        Console.WriteLine(string.Join(", ", high));

        var names = new Dictionary<int, string>
        {
            [1] = "Ada",
            [2] = "Grace"
        };
        if (names.TryGetValue(1, out string who))
            Console.WriteLine(who);

        int firstHigh = scores.FirstOrDefault(s => s > 90);   // 99
        Console.WriteLine(firstHigh);
    }
}
```
