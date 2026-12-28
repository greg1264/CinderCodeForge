# Errors: return codes, bool + out, exceptions
tags: error, exception, try, catch, throw, error code, bool return, fail, error handling, noexcept, std::runtime_error, what
about: Ways to report that something failed, and which to use where.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Game/engine code (CRYENGINE included) usually avoids exceptions: return `bool`, an `std::optional`, or an enum result, and log the reason.
- Exceptions: `throw std::runtime_error("why");` and `catch (const std::exception& e)`. Catch by const reference.
- Standard library functions like `std::stoi`, `vector::at`, `std::filesystem` (without error_code) can throw: catch them or use the non-throwing versions.
- Never let an exception escape a destructor or a callback from C code / the engine.

```cpp
#include <cstdio>
#include <stdexcept>
#include <string>

enum class LoadResult { Ok, NotFound, BadFormat };

LoadResult LoadLevel(const std::string& name, int& outSize)
{
    if (name.empty()) return LoadResult::NotFound;
    if (name.find(".lvl") == std::string::npos) return LoadResult::BadFormat;
    outSize = 42;
    return LoadResult::Ok;
}

int ParsePositive(const std::string& text)
{
    int v = std::stoi(text);                          // may throw
    if (v <= 0) throw std::invalid_argument("must be positive: " + text);
    return v;
}

int main()
{
    int size = 0;
    switch (LoadLevel("forest.lvl", size))
    {
    case LoadResult::Ok:        std::printf("loaded, size %d\n", size); break;
    case LoadResult::NotFound:  std::printf("not found\n"); break;
    case LoadResult::BadFormat: std::printf("bad format\n"); break;
    }

    for (const char* t : {"5", "-3", "abc"})
    {
        try
        {
            std::printf("ok %d\n", ParsePositive(t));
        }
        catch (const std::exception& e)
        {
            std::printf("error: %s\n", e.what());
        }
    }
    return 0;
}
```
