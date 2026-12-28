# LINQ ordering, skipping, and taking
tags: LINQ, OrderBy, ThenBy, OrderByDescending, Skip, Take, SkipWhile, TakeWhile, page, sort
about: Sort, then page or slice the results.
status: tested (compiled with csc /dotnet and run)
---
- `OrderBy` / `OrderByDescending` then `ThenBy` / `ThenByDescending` for multi-key sorts.
- `Skip(n).Take(m)` is the usual way to page results.
- `SkipWhile` / `TakeWhile` stop based on a condition instead of a count.
- Sorting is not deferred in the same way: the whole sequence is ordered when you start enumerating.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Score
{
    public string Name { get; set; } = "";
    public int Points { get; set; }
    public int Level { get; set; }
}

class Program
{
    static void Main()
    {
        var scores = new List<Score>
        {
            new() { Name = "Ada",   Points = 90, Level = 2 },
            new() { Name = "Grace", Points = 95, Level = 1 },
            new() { Name = "Alan",  Points = 90, Level = 1 },
            new() { Name = "Edsger",Points = 80, Level = 3 }
        };

        // highest points, then lowest level
        var ranked = scores.OrderByDescending(s => s.Points)
                           .ThenBy(s => s.Level)
                           .ToList();

        // page 2 of size 2 (zero-based)
        int page = 1, size = 2;
        var pageItems = ranked.Skip(page * size).Take(size).ToList();

        foreach (var s in pageItems)
            Console.WriteLine($"{s.Name} {s.Points} (lvl {s.Level})");

        // take while points stay above 85
        var top = ranked.TakeWhile(s => s.Points > 85).Select(s => s.Name);
        Console.WriteLine(string.Join(", ", top));
    }
}
```
