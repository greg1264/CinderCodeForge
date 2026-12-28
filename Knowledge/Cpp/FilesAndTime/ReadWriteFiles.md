# Reading and writing text files (fstream)
tags: file, read file, write file, fstream, ifstream, ofstream, getline, line by line, save, load, text file, append, binary file
about: Save and load text, line by line, with error checks.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::ofstream out(path);` writes (replaces the file); add `std::ios::app` to append.
- `std::ifstream in(path);` then `if (!in)` to check it opened. Read lines with `while (std::getline(in, line))`.
- Binary: open with `std::ios::binary` and use `read`/`write` with a byte count.
- The file closes itself when the stream object goes away.
- In CRYENGINE game code use the engine's file system (gEnv->pCryPak) for files inside .pak archives; std::fstream only sees real files on disk.

```cpp
#include <cstdio>
#include <fstream>
#include <string>
#include <vector>

bool SaveLines(const std::string& path, const std::vector<std::string>& lines)
{
    std::ofstream out(path);
    if (!out) return false;
    for (const auto& l : lines) out << l << '\n';
    return static_cast<bool>(out);
}

bool LoadLines(const std::string& path, std::vector<std::string>& lines)
{
    std::ifstream in(path);
    if (!in) return false;
    std::string line;
    while (std::getline(in, line))
    {
        if (!line.empty() && line.back() == '\r') line.pop_back();   // Windows line endings
        lines.push_back(line);
    }
    return true;
}

int main()
{
    const std::string path = "library_test.txt";
    SaveLines(path, {"speed=5", "name=Ana"});

    { std::ofstream add(path, std::ios::app); add << "level=3\n"; }   // append

    std::vector<std::string> lines;
    if (!LoadLines(path, lines)) { std::printf("could not open %s\n", path.c_str()); return 1; }
    for (const auto& l : lines) std::printf("[%s]\n", l.c_str());

    struct Header { int version; float scale; } h{2, 1.5f}, back{};
    { std::ofstream b("library_test.bin", std::ios::binary); b.write(reinterpret_cast<const char*>(&h), sizeof(h)); }
    { std::ifstream b("library_test.bin", std::ios::binary); b.read(reinterpret_cast<char*>(&back), sizeof(back)); }
    std::printf("binary: v%d scale %.1f\n", back.version, back.scale);

    std::remove(path.c_str());
    std::remove("library_test.bin");
    return 0;
}
```
