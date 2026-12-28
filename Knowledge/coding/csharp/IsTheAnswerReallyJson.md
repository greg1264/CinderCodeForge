# JSON parse error although the server said 200
tags: json, parse error, invalid start of a value, html instead of json, bom, content type, unexpected character, < is an invalid
about: Check that an answer is JSON before you parse it, and show its first characters.
status: compiled and checked with .NET 10
---
A wrong address often answers 200 with an HTML page: a router, a login page, a hoster's "coming soon". The parser then complains about "<".

```csharp
static JsonDocument ParseAnswer(string text, string from)
{
	var body = text.TrimStart('\uFEFF', ' ', '\r', '\n', '\t');            // BOM and blank lines
	if (body.Length == 0 || (body[0] != '{' && body[0] != '['))
		throw new InvalidDataException($"{from} did not send JSON: {body[..Math.Min(80, body.Length)]}");
	try { return JsonDocument.Parse(body); }
	catch (JsonException ex) { throw new InvalidDataException($"{from} sent broken JSON: {ex.Message}", ex); }
}
```

- Put the address and the first 80 characters in the message. That line solves it without a debugger.
- The same check belongs into a proxy or a list of addresses: 200 with HTML means "try the next one".
- Don't show the whole answer. It can hold data that has no business in a log.
