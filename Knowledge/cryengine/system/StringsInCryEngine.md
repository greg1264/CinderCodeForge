# string, CryPathString, CSharedString
tags: string, crystring, format, compare, lower case, substr, find, csharedstring, std::string, path, trim
about: CRYENGINE's own string: what it can do and which one goes where.
status: names checked against the CRYENGINE 5.7 headers (CryString.h, SharedString.h); written for this note, not run in a game
---
```cpp
string name = "Door";                              // CryString; not std::string
string text;
text.Format("%s_%02d", name.c_str(), 7);           // Door_07
if (name.compareNoCase("door") == 0) { }
if (name.find("oo") != string::npos) { }
const string lower = string(name).MakeLower();     // copy first: MakeLower changes the string itself
name.replace(' ', '_');
name.Trim();

Schematyc::CSharedString shared = text.c_str();     // for properties and node pins
const char* szText = shared.c_str();
```

| Type | For |
|---|---|
| `string` | members and locals in game code |
| `Schematyc::CSharedString` | reflected properties, function pins, signals |
| `const char*` | function parameters |

- `const char* sz = MakeName().c_str();` points into a string that is already gone. Keep the string in a variable.
- `szA == szB` compares addresses, not text. Use strcmp or a string.
- Names of assets and levels differ in case between machines. Compare without case.
