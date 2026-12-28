# LINQ grouping and aggregation
tags: LINQ, GroupBy, Aggregate, Sum, Average, Count, Min, Max, grouping, reduce
about: Group items by a key and compute totals, averages, or custom reductions.
status: tested (compiled with csc /dotnet and run)
---
- `GroupBy` produces groups; each group has a Key and the items that matched it.
- `Sum`, `Average`, `Min`, `Max`, `Count` work on numbers or on a selector.
- `Aggregate` is the general fold: start with a seed and combine each element.
- Prefer the specific operators (Sum etc.) when they fit; use Aggregate for custom logic.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Sale
{
    public string Product { get; set; } = "";
    public int Qty { get; set; }
    public decimal Price { get; set; }
}

class Program
{
    static void Main()
    {
        var sales = new List<Sale>
        {
            new() { Product = "book", Qty = 2, Price = 10m },
            new() { Product = "pen",  Qty = 5, Price = 1.5m },
            new() { Product = "book", Qty = 1, Price = 10m }
        };

        // total revenue per product
        var byProduct = sales.GroupBy(s => s.Product)
                             .Select(g => new
                             {
                                 Product = g.Key,
                                 Revenue = g.Sum(s => s.Qty * s.Price),
                                 Units = g.Sum(s => s.Qty)
                             })
                             .OrderByDescending(x => x.Revenue)
                             .ToList();

        foreach (var row in byProduct)
            Console.WriteLine($"{row.Product}: {row.Units} units, {row.Revenue:C}");

        // custom aggregate: longest product name
        string longest = sales.Select(s => s.Product)
                              .Aggregate("", (best, next) => next.Length > best.Length ? next : best);
        Console.WriteLine(longest);
    }
}
```
