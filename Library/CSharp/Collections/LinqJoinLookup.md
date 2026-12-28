# LINQ joins and lookups
tags: LINQ, Join, GroupJoin, ToLookup, ToDictionary, left join, inner join
about: Combine two sequences by a key, or build fast lookups.
status: tested (compiled with csc /dotnet and run)
---
- `Join` is an inner join: only matching pairs.
- `GroupJoin` is the left-join style: every left item, with a (possibly empty) group of matches.
- `ToLookup` and `ToDictionary` turn a sequence into a fast key→value map. `ToDictionary` throws on duplicate keys; `ToLookup` allows them.
- Prefer these over nested loops when you need to match two lists.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Customer { public int Id { get; set; } public string Name { get; set; } = ""; }
class Order    { public int CustomerId { get; set; } public string Item { get; set; } = ""; }

class Program
{
    static void Main()
    {
        var customers = new List<Customer>
        {
            new() { Id = 1, Name = "Ada" },
            new() { Id = 2, Name = "Grace" }
        };
        var orders = new List<Order>
        {
            new() { CustomerId = 1, Item = "book" },
            new() { CustomerId = 1, Item = "pen" },
            new() { CustomerId = 3, Item = "lamp" }   // no matching customer
        };

        // inner join
        var joined = customers.Join(orders,
                                    c => c.Id,
                                    o => o.CustomerId,
                                    (c, o) => $"{c.Name} bought {o.Item}")
                              .ToList();
        Console.WriteLine(string.Join("\n", joined));

        // left join via GroupJoin
        var left = customers.GroupJoin(orders,
                                       c => c.Id,
                                       o => o.CustomerId,
                                       (c, os) => new { c.Name, Items = os.Select(o => o.Item).ToList() })
                            .ToList();
        foreach (var row in left)
            Console.WriteLine($"{row.Name}: {(row.Items.Count == 0 ? "(none)" : string.Join(", ", row.Items))}");

        // fast lookup by id
        var byId = customers.ToDictionary(c => c.Id);
        Console.WriteLine(byId[1].Name);
    }
}
```
