# std::string basics
tags: string, std::string, text, append, +=, substr, find text, replace, length, size, empty, compare strings, c_str, char array
about: Make, join, search, cut and compare text with std::string.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::string` manages its own memory. Join with `+` or `+=`.
- `s.find("x")` returns the position or `std::string::npos` if not found. ALWAYS compare with npos.
- `s.substr(start, count)`: piece of the text.
- `s.c_str()` gives a `const char*` for C functions and engine APIs. Don't keep it after the string changes.
- `==` compares the text (for `const char*` it compares addresses: use std::string or strcmp).
- Check `empty()` before `s[0]` or `s.back()`.

```cpp
#include <cstdio>
#include <string>

int main()
{
    std::string name = "level";
    name += "_01";
    std::string path = "Assets/" + name + ".cry";

    size_t dot = path.find('.');
    if (dot != std::string::npos)
        std::printf("extension: %s\n", path.substr(dot + 1).c_str());

    size_t slash = path.rfind('/');                         // search from the end
    std::string file = (slash == std::string::npos) ? path : path.substr(slash + 1);

    std::string text = "red red blue";
    for (size_t pos = text.find("red"); pos != std::string::npos; pos = text.find("red", pos + 5))
        text.replace(pos, 3, "green");                      // replace every "red"

    std::printf("%s | %s | %s | %zu chars\n", path.c_str(), file.c_str(), text.c_str(), text.size());
    std::printf("same? %d, starts with 'level'? %d\n",
                name == "level_01", name.rfind("level", 0) == 0);
    return 0;
}
```
