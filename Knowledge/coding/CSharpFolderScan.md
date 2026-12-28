# C#: scan a folder and all its subfolders (sizes, file lists)
tags: csharp, c#, folder, directory, folder size, enumeratefiles, enumerationoptions, ignoreinaccessible, attributestoskip, hidden files, system files, access denied, recursive, winforms
about: EnumerationOptions skips hidden and system files unless you say AttributesToSkip = 0, so folder sizes come out too small.
status: lesson (FolderSizes agent run 2026-12-23), checked with .NET 10
---
**Rule:** `new EnumerationOptions { ... }` has `AttributesToSkip = Hidden | System` by default. For sizes, backups or "every file", set it to 0.

**Wrong** (no error, but everything in hidden folders like AppData is missing)
```csharp
var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true };
```

**Correct**
```csharp
var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = 0 };
long size = 0;
foreach (string file in Directory.EnumerateFiles(path, "*", options))
{
    try { size += new FileInfo(file).Length; }
    catch (IOException) { }                    // deleted since it was listed
    catch (UnauthorizedAccessException) { }
}
```

- `SearchOption.AllDirectories` does count hidden files, but it stops with an exception at the first folder it may not open: everything after it is missing.
- `IgnoreInaccessible = true` skips folders you may not open and goes on.
- In a window: run the scan in `await Task.Run(...)`, report progress with `IProgress<T>`.
