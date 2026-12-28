# std::string_view (read-only text without copying)
tags: string_view, std::string_view, view, no copy, substring, const char*, parse, read only text
about: Pass and cut text without copying it.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::string_view` is a pointer + length looking at text that lives somewhere else. Cheap to pass by value.
- Great for parameters that only read: accepts std::string, "literals" and char arrays.
- `remove_prefix` / `substr` don't copy.
- It does NOT own the text: never keep a string_view to a temporary string.
- It's not null-terminated: don't pass `.data()` to functions that expect a C string. Make a `std::string(view)` first.

```cpp
#include <cstdio>
#include <string>
#include <string_view>

size_t CountChar(std::string_view text, char c)
{
    size_t n = 0;
    for (char ch : text) if (ch == c) ++n;
    return n;
}

std::string_view FileName(std::string_view path)
{
    size_t slash = path.find_last_of("/\\");
    return slash == std::string_view::npos ? path : path.substr(slash + 1);
}

int main()
{
    std::string owned = "Assets/Textures/rock_diff.dds";
    std::printf("%zu slashes\n", CountChar(owned, '/'));
    std::printf("%zu dots\n", CountChar("a.b.c", '.'));

    std::string_view name = FileName(owned);       // points into 'owned', no copy
    std::string copy(name);                        // make a real string when you need to keep it / need c_str()
    std::printf("%s\n", copy.c_str());

    // std::string_view bad = FileName(std::string("x/y.txt"));   // WRONG: the temporary string dies at the ;
    return 0;
}
```
