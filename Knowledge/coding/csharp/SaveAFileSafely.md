# Save without ever losing the old file
tags: save file, atomic write, temp file, file.move, power loss, corrupt json, half written, settings lost, empty file
about: Write to a second file, then swap, and try again when a virus scanner holds it.
status: compiled and checked with .NET 10
---
WriteAllText empties the file first. A crash or power cut in that moment leaves 0 bytes, and the settings are gone.

```csharp
static bool SaveText(string path, string text, Action<string> log)
{
	Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
	var temp = path + ".tmp";
	for (var attempt = 1; ; attempt++)
	{
		try
		{
			File.WriteAllText(temp, text);
			File.Move(temp, path, overwrite: true);          // one step on the same drive
			return true;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			if (attempt >= 5) { log($"could not save {path}: {ex.Message}"); return false; }
			Thread.Sleep(100 * attempt);                      // scanner or backup holds it for a moment
		}
	}
}
```

- The temp file must be in the same folder. Moving between drives is a copy again.
- Never fail silently: the user thinks it was saved.
- Two threads saving at once need a lock round the whole function.
- The other half is reading: coding/csharp/ReadABrokenFile.
