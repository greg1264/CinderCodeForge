# LINQ deferred execution and materialization
tags: LINQ, deferred, lazy, ToList, ToArray, ToHashSet, multiple enumeration, side effects
about: Queries run only when you iterate them. Materialize when you need a stable result.
status: tested (compiled with csc /dotnet and run)
---
- Most LINQ operators are deferred: the query is just a plan until you `foreach`, call `ToList`, `Count`, `First`, etc.
- Enumerating the same query twice re-runs it. If the source changes, the results change.
- Call `ToList()` / `ToArray()` / `ToHashSet()` when you want a snapshot.
- Avoid side effects (printing, modifying external state) inside a deferred query.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var numbers = new List<int> { 1, 2, 3 };

        // deferred: nothing happens yet
        var doubled = numbers.Where(n => n > 1).Select(n => n * 2);

        numbers.Add(4);   // source changed before we run the query

        // now it runs, and sees the new 4
        Console.WriteLine(string.Join(", ", doubled));   // 4, 6, 8

        // materialize immediately
        var snapshot = numbers.Where(n => n > 1).Select(n => n * 2).ToList();
        numbers.Add(5);
        Console.WriteLine(string.Join(", ", snapshot));  // still 4, 6, 8
    }
}
```
