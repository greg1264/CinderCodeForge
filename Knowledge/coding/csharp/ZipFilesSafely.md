# Make and unpack zip files
tags: zip, unzip, ziparchive, extract, compress, zip slip, backup, package, createentryfromfile, folder to zip
about: Pack a folder without its rubbish and unpack a foreign zip without surprises.
status: compiled and checked with .NET 10
---
```csharp
static void Pack(string folder, string zipPath)
{
	using var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create);
	foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
	{
		var name = Path.GetRelativePath(folder, file).Replace('\\', '/');       // zip wants forward slashes
		if (name.Split('/').Any(part => part is "bin" or "obj" or ".vs")) continue;
		zip.CreateEntryFromFile(file, name, CompressionLevel.Optimal);
	}
}

static void Unpack(string zipPath, string folder, long maxBytes)
{
	using var zip = ZipFile.OpenRead(zipPath);
	if (zip.Entries.Sum(entry => entry.Length) > maxBytes) throw new InvalidDataException("zip is too big when unpacked");
	Directory.CreateDirectory(folder);
	zip.ExtractToDirectory(folder, overwriteFiles: false);                         // refuses names like ../../x
}
```

- Taking entries out by hand (`Path.Combine(folder, entry.FullName)`) is the dangerous way: a name with `..` writes outside the folder.
- The zip must not be inside the folder it packs.
- Unpack to a new folder, check it, then swap. A broken zip half unpacked over a working program is worse than no update.
