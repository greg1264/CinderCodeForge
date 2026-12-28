# Read and write files the engine's way
tags: file, crypak, fopen, pak, read file, write file, %user%, save path, isfileexist, asset path, findfirst
about: Use gEnv->pCryPak so files are found loose and in .pak, and write only to %USER%.
status: names checked against the CRYENGINE 5.7 headers (ICryPak.h); written for this note, not run in a game
---
```cpp
if (FILE* pFile = gEnv->pCryPak->FOpen("Libs/Config/waves.txt", "rb"))
{
	const size_t size = gEnv->pCryPak->FGetSize(pFile);
	std::vector<char> text(size + 1, '\0');
	gEnv->pCryPak->FReadRaw(text.data(), 1, size, pFile);
	gEnv->pCryPak->FClose(pFile);
}

gEnv->pCryPak->MakeDir("%USER%/MySaves");
if (FILE* pOut = gEnv->pCryPak->FOpen("%USER%/MySaves/slot1.txt", "wb"))
{
	gEnv->pCryPak->FWrite(content.c_str(), 1, content.length(), pOut);
	gEnv->pCryPak->FClose(pOut);
}
```

- std::ifstream and plain fopen find the file on your PC and not in the finished game, where assets are in .pak files.
- Asset paths have no drive and no leading slash: "objects/door.cgf".
- The assets folder can be read-only on a player's PC. Saves and settings go to %USER%.
- Make the folder before you write. FOpen doesn't create folders.
- For structured data use XML: cryengine/data/SaveAnXmlFile.
