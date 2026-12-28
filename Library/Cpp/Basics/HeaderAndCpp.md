# Splitting code into .h and .cpp files
tags: header, .h, .cpp, include, pragma once, declaration, definition, split into files, forward declaration, inline, linker, LNK2019, LNK2005, multiple definition
about: What goes in the header, what goes in the .cpp, and why the linker complains.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `.h` = declarations (what exists): class layouts, function signatures, constants. Start with `#pragma once`.
- `.cpp` = definitions (how it works): function bodies. Every .cpp is compiled on its own, then the linker joins them.
- A .cpp `#include`s the headers it needs, its OWN header first after the precompiled header.
- Function bodies written in a header must be inside the class or marked `inline`, or two .cpp files including it give LNK2005 "already defined".
- Forward declaration `class Enemy;` in a header is enough for pointers/references. Include the real header in the .cpp.
- LNK2019 "unresolved external symbol" = declared but never defined (or the .cpp isn't in the build / CMakeLists).

The example below shows three files in one block; in a project they are separate files.

```cpp
// ===== Counter.h =====
#pragma once
#include <string>

class Counter
{
public:
    explicit Counter(std::string name);
    void Add(int amount);
    int  Get() const { return m_value; }        // small body inside the class: fine in a header
    const std::string& Name() const;

private:
    std::string m_name;
    int m_value = 0;
};

inline int Twice(int v) { return v * 2; }       // free function in a header: needs 'inline'

// ===== Counter.cpp =====
// #include "Counter.h"
Counter::Counter(std::string name) : m_name(std::move(name)) {}
void Counter::Add(int amount) { m_value += amount; }
const std::string& Counter::Name() const { return m_name; }

// ===== main.cpp =====
// #include "Counter.h"
#include <cstdio>
int main()
{
    Counter c("coins");
    c.Add(Twice(5));
    std::printf("%s = %d\n", c.Name().c_str(), c.Get());
    return 0;
}
```
