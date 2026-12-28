# Is this really a picture?
tags: magic bytes, file type, signature, png, jpg, webp, upload check, content type, extension, header bytes, image check
about: Look at the first bytes, not at the file name or what the browser says.
status: compiled and checked with .NET 10
---
```csharp
static string? ImageType(ReadOnlySpan<byte> head)          // the first 12 bytes are enough
{
	if (head.Length < 12) return null;
	if (head[..3].SequenceEqual((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF])) return "jpg";
	if (head[..8].SequenceEqual((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])) return "png";
	if (head[..4].SequenceEqual("RIFF"u8) && head[8..12].SequenceEqual("WEBP"u8)) return "webp";
	if (head[..6].SequenceEqual("GIF87a"u8) || head[..6].SequenceEqual("GIF89a"u8)) return "gif";
	return null;
}
```

- The name you store the file under is your own (a Guid) with the type found here. Never the uploaded name.
- SVG isn't in the list on purpose: it is text that can hold scripts.
- The right first bytes don't make a safe picture. Limit the size and the number of pixels too.
- ZIP starts with "PK", PDF with "%PDF", an .exe with "MZ".
