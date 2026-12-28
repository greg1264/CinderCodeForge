# Formatting text output (printf, ostringstream)
tags: printf, format, ostringstream, stringstream, output, print, padding, decimals, hex, setw, setprecision, log
about: Build nicely formatted text: decimals, padding, hex, tables.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `printf`/`snprintf` format codes: `%d` int, `%u` unsigned, `%zu` size_t, `%lld` long long, `%f` float/double, `%.2f` two decimals, `%5d` pad to 5, `%-10s` left-align, `%08X` hex with zeros, `%s` needs `.c_str()`.
- Wrong code for the type = garbage or crash (compilers warn with -Wall / /W4).
- `std::ostringstream` builds a string with `<<` and is type-safe (slower, wordier).
- C++20 has `std::format`; CRYENGINE 5.7 projects use C++17, so stick to these.

```cpp
#include <cstdio>
#include <iomanip>
#include <sstream>
#include <string>

int main()
{
    std::printf("|%5d|%-5d|%05d|\n", 42, 42, 42);
    std::printf("|%.2f|%8.3f|%e|\n", 3.14159, 2.5, 12345.678);
    std::printf("|%-10s|%10s|\n", "left", "right");
    std::printf("hex %X, %08x\n", 255u, 48879u);

    size_t count = 3;
    long long big = 1234567890123LL;
    std::printf("count %zu, big %lld\n", count, big);

    std::ostringstream ss;
    ss << "pos(" << std::fixed << std::setprecision(1) << 1.25 << ", " << 2.0 << ")"
       << " id=" << std::setw(4) << std::setfill('0') << 7;
    std::string text = ss.str();
    std::printf("%s\n", text.c_str());
    return 0;
}
```
