# Strings: interpolation, concatenation, and common methods
tags: string, interpolation, $, +, ToUpper, Contains, Split, Join, StringBuilder
about: How to build and work with text.
status: tested (compiled with csc /dotnet and run)
---
- Use `$"..."` interpolation for readable formatting.
- `string` is immutable. For many concatenations in a loop use `StringBuilder`.
- `Contains`, `StartsWith`, `Split`, `Join` cover most everyday needs.

```csharp
using System;
using System.Text;

class Program
{
    static void Main()
    {
        string name = "Ada";
        int score = 42;
        string line = $"{name} scored {score}";
        Console.WriteLine(line.ToUpper());

        string csv = "a,b,c";
        string[] parts = csv.Split(',');
        Console.WriteLine(string.Join(" | ", parts));

        var sb = new StringBuilder();
        for (int i = 0; i < 3; i++) sb.Append(i).Append(' ');
        Console.WriteLine(sb.ToString());
    }
}
```
