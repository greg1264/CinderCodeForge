# Names from players as file names
tags: file name, save name, sanitize, slot name, invalid characters, path traversal, autosave, illegal characters
about: Turn any text into a file name that works and can't leave the folder.
status: compiled and checked with g++ 13
---
```cpp
string SafeFileName(const char* szName, const char* szFallback)
{
	string safe;
	for (const char* p = szName; p != nullptr && *p != '\0' && safe.length() < 64; ++p)
	{
		const unsigned char c = static_cast<unsigned char>(*p);      // isalnum with a negative char crashes
		if (std::isalnum(c) || c == '-' || c == '_') safe += static_cast<char>(c);
	}
	return safe.empty() ? string(szFallback) : safe;
}
```

- Allow what is good instead of removing what is bad. The list of bad ones is never complete (`:`, `?`, `..`, `\`, line breaks).
- "Game 1" and "Game1" become the same file. If that matters, keep the shown name inside the file and number the files.
- Then build the path yourself: `path.Format("%%USER%%/Saves/%s.xml", safe.c_str());` with double percent signs.
