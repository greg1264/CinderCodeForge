# A broken settings file must not wipe everything
tags: load settings, corrupt file, backup, .bak, recover, deserialize failed, defaults overwrite, lost data, json file
about: When a file can't be read, keep it, take the backup, and never save defaults over it.
status: compiled and checked with .NET 10
---
The usual way to lose all data: the file can't be parsed, the program starts with empty defaults, and the next save writes them over the real data.

```csharp
static T? Load<T>(string path, Action<string> log) where T : class
{
	if (!File.Exists(path) && File.Exists(path + ".tmp")) File.Move(path + ".tmp", path);     // save was cut off
	var data = TryRead<T>(path);
	if (data is not null)
	{
		File.Copy(path, path + ".bak", true);                                     // known to be good
		return data;
	}
	if (File.Exists(path))
	{
		var kept = $"{path}.unreadable-{DateTime.Now:yyyyMMdd-HHmmss}";
		File.Copy(path, kept, true);
		log($"could not read {path}, kept it as {Path.GetFileName(kept)}, using the backup");
	}
	return TryRead<T>(path + ".bak");                                              // null = really the first start
}

static T? TryRead<T>(string path) where T : class
{
	try { return File.Exists(path) ? JsonSerializer.Deserialize<T>(File.ReadAllText(path)) : null; }
	catch (Exception ex) when (ex is JsonException or IOException) { return null; }
}
```

- The backup is made when a file was read fine, not when saving. A bad save would otherwise spoil both.
- For a new field give the property a default value. Old files don't have it.
