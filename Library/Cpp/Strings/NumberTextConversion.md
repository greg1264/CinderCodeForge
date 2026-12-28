# Numbers to text and text to numbers
tags: to_string, stoi, stof, atoi, convert, string to int, int to string, parse, number, sprintf, snprintf, format, from_chars
about: Turn numbers into text and parse text into numbers safely.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Number -> text: `std::to_string(42)` or `snprintf` when you want formatting ("%.2f", leading zeros).
- Text -> number: `std::stoi` / `std::stof` throw an exception on bad input. `std::from_chars` (C++17, <charconv>) doesn't throw and tells you if it worked; it's the safe choice for files and user input.
- `atoi` returns 0 on bad input, so you can't tell "0" from "abc". Avoid it.

Common mistakes:
- `std::to_string(1.5f)` gives "1.500000". Use snprintf for nice floats.
- `sprintf` with a too-small buffer overflows. Use `snprintf(buf, sizeof(buf), ...)`.

```cpp
#include <charconv>
#include <cstdio>
#include <string>
#include <system_error>

bool ParseInt(const std::string& text, int& out)
{
    const char* first = text.data();
    const char* last = text.data() + text.size();
    auto [ptr, ec] = std::from_chars(first, last, out);
    return ec == std::errc() && ptr == last;          // whole text was a number
}

int main()
{
    std::string a = std::to_string(42);
    char buf[64];
    std::snprintf(buf, sizeof(buf), "pos %.2f, frame %04d", 3.14159f, 7);
    std::printf("%s | %s\n", a.c_str(), buf);

    int value = 0;
    for (const char* t : {"123", "12x", "", "-7"})
    {
        if (ParseInt(t, value)) std::printf("'%s' -> %d\n", t, value);
        else                    std::printf("'%s' is not a number\n", t);
    }

    try
    {
        float f = std::stof("2.5");
        std::printf("stof: %.1f\n", f);
        std::stoi("abc");                               // throws
    }
    catch (const std::exception& e)
    {
        std::printf("stoi failed: %s\n", e.what());
    }
    return 0;
}
```
