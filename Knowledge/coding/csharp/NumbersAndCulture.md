# 1.5 becomes 15: numbers, dates and culture
tags: culture, invariantculture, decimal parse, comma, decimal point, date format, tostring, double.parse, german, locale
about: Files and web use the invariant culture, the screen uses the user's.
status: compiled and checked with .NET 10
---
On a German Windows `double.Parse("1.5")` gives 15: the dot counts as a thousands separator there.

```csharp
// files, JSON, web, command lines
var number = double.Parse(text, CultureInfo.InvariantCulture);
var line = value.ToString(CultureInfo.InvariantCulture);
var formatted = string.Create(CultureInfo.InvariantCulture, $"speed={value:0.00}");
var stamp = when.ToString("o", CultureInfo.InvariantCulture);            // 2026-03-04T05:06:07.0000000Z

// what a person typed or reads
var typed = double.TryParse("2,5", NumberStyles.Float, CultureInfo.CurrentCulture, out var result) ? result : 0;
var shown = when.ToLocalTime().ToString("g");
```

- `$"{value}"` uses the current culture. In a CSV or a config file that is a bug waiting for a customer abroad.
- Money is decimal, never double: 0.1 + 0.2 isn't 0.3 in double.
- Store times as UTC (DateTime.UtcNow), show them as local time.
- Turkish i: compare names with StringComparison.OrdinalIgnoreCase, not with ToLower().
