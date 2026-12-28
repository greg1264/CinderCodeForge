# Split, join, trim and lower-case text
tags: split, tokenize, join, trim, whitespace, lowercase, uppercase, tolower, toupper, case insensitive, delimiter, csv, starts with, ends with
about: Everyday text helpers that the standard library doesn't have ready-made.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- These are small helpers you copy into your own code (C++17 has no split/trim).
- `std::tolower` needs `unsigned char`, or characters above 127 crash in debug builds.
- Case-insensitive compare: lower-case both sides, then compare.

```cpp
#include <algorithm>
#include <cctype>
#include <cstdio>
#include <string>
#include <vector>

std::vector<std::string> Split(const std::string& text, char sep)
{
    std::vector<std::string> parts;
    size_t start = 0;
    while (true)
    {
        size_t pos = text.find(sep, start);
        parts.push_back(text.substr(start, pos - start));
        if (pos == std::string::npos) break;
        start = pos + 1;
    }
    return parts;
}

std::string Join(const std::vector<std::string>& parts, const std::string& sep)
{
    std::string out;
    for (size_t i = 0; i < parts.size(); ++i) { if (i) out += sep; out += parts[i]; }
    return out;
}

std::string Trim(const std::string& s)
{
    size_t b = s.find_first_not_of(" \t\r\n");
    if (b == std::string::npos) return "";
    size_t e = s.find_last_not_of(" \t\r\n");
    return s.substr(b, e - b + 1);
}

std::string ToLower(std::string s)
{
    std::transform(s.begin(), s.end(), s.begin(), [](unsigned char c) { return static_cast<char>(std::tolower(c)); });
    return s;
}

bool EndsWith(const std::string& s, const std::string& end)
{
    return s.size() >= end.size() && s.compare(s.size() - end.size(), end.size(), end) == 0;
}

int main()
{
    auto parts = Split("wood, stone ,iron", ',');
    for (auto& p : parts) p = Trim(p);
    std::printf("[%s]\n", Join(parts, "|").c_str());
    std::printf("%s %d %d\n", ToLower("Texture.DDS").c_str(),
                EndsWith(ToLower("Texture.DDS"), ".dds"), ToLower("ABC") == ToLower("abc"));
    return 0;
}
```
