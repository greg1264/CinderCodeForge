# LINQ filtering and projection
tags: LINQ, Where, Select, SelectMany, OfType, Cast, filter, project, map, flatten
about: Filter items, transform them, and flatten nested collections.
status: tested (compiled with csc /dotnet and run)
---
- `Where` keeps items that match a condition.
- `Select` turns each item into something else (a projection).
- `SelectMany` flattens a collection of collections into one sequence.
- `OfType<T>()` keeps only items that are actually of type T (safe cast).
- These are deferred: nothing runs until you iterate or call ToList/ToArray/Count/etc.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Order
{
    public string Customer { get; set; } = "";
    public List<string> Items { get; set; } = new();
}

class Program
{
    static void Main()
    {
        var orders = new List<Order>
        {
            new() { Customer = "Ada", Items = new() { "book", "pen" } },
            new() { Customer = "Grace", Items = new() { "lamp" } },
            new() { Customer = "Ada", Items = new() { "notebook" } }
        };

        // names of customers who ordered more than one item
        var multi = orders.Where(o => o.Items.Count > 1)
                          .Select(o => o.Customer)
                          .Distinct()
                          .ToList();
        Console.WriteLine(string.Join(", ", multi));   // Ada

        // every item across all orders (flattened)
        var allItems = orders.SelectMany(o => o.Items).ToList();
        Console.WriteLine(string.Join(", ", allItems)); // book, pen, lamp, notebook

        // only strings from a mixed list
        object[] mixed = { 1, "hello", 2, "world" };
        var texts = mixed.OfType<string>().ToList();
        Console.WriteLine(string.Join(", ", texts));
    }
}
```
