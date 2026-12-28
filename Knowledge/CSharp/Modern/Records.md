# Records and init-only properties
tags: record, init, with, positional record, value equality, immutable
about: Lightweight immutable data types with value equality.
status: tested (compiled with csc /dotnet and run)
---
- `record` gives you value equality, `ToString`, and a copy `with` expression for free.
- Positional records are the shortest form: `record Point(int X, int Y);`.
- `init` setters can only be set at construction time.
- Use records for data that should not change after creation.

```csharp
using System;

record Point(int X, int Y);

record Player(string Name, int Score)
{
    public Player BumpScore(int delta) => this with { Score = Score + delta };
}

class Program
{
    static void Main()
    {
        var p1 = new Point(1, 2);
        var p2 = new Point(1, 2);
        Console.WriteLine(p1 == p2);          // true (value equality)

        var ada = new Player("Ada", 10);
        var better = ada.BumpScore(5);
        Console.WriteLine(better);            // Player { Name = Ada, Score = 15 }
        Console.WriteLine(ada.Score);         // still 10
    }
}
```
