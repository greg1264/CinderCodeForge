# A file name from a request
tags: path traversal, dot dot, download file, combine, getfullpath, startswith, security, serve file, relative path, folder escape
about: Make sure a requested path can't leave the folder you share.
status: compiled and checked with .NET 10
---
`Path.Combine(root, "../../secret.txt")` leaves the folder, and `Path.Combine(root, "C:\\x")` ignores the root completely.

```csharp
static string? SafePath(string root, string? requested)
{
	if (string.IsNullOrWhiteSpace(requested)) return null;
	var rootFull = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)) + Path.DirectorySeparatorChar;
	string full;
	try { full = Path.GetFullPath(Path.Combine(rootFull, requested.Replace('/', Path.DirectorySeparatorChar))); }
	catch (ArgumentException) { return null; }
	return full.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase) ? full : null;
}
```

- The separator at the end matters: without it "/srv/ab" counts as being inside "/srv/a".
- Check after GetFullPath, never by searching for "..". There are too many ways to write it.
- Then check **may this person** read it. Inside the folder isn't the same as allowed.
- For things not allowed answer 404, not 403. 403 tells that the file exists.
