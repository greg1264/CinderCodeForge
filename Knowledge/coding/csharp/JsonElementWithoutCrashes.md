# JsonElement throws on the wrong type
tags: jsonelement, trygetproperty, getstring, invalidoperationexception, valuekind, missing property, null, tryget, json reading
about: Read single values from unknown JSON without an exception for each surprise.
status: compiled and checked with .NET 10
---
TryGetProperty only says that the name exists. `GetString()` on a number and `TryGetInt32` on a text both **throw**.

```csharp
static string Text(JsonElement node, string name, string fallback = "") =>
	node.ValueKind == JsonValueKind.Object && node.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
		? value.GetString() ?? fallback : fallback;

static int Number(JsonElement node, string name, int fallback = 0) =>
	node.ValueKind == JsonValueKind.Object && node.TryGetProperty(name, out var value)
		&& value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : fallback;
```

- TryGetProperty itself throws when the element isn't an object. That is what the first check is for.
- Names are case-sensitive here: "Name" isn't "name". A class with PropertyNameCaseInsensitive = true is easier for bigger data.
- After `using var document` ends, its elements are dead. Clone() what you keep.
