# References (&)
tags: reference, &, alias, pass by reference, out parameter, const reference, dangling reference, ref
about: A reference is a second name for an existing variable: change one, the other changes.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `int& r = x;` makes `r` another name for `x`. It must be set when created and can never point somewhere else.
- Pass by reference to let a function change the caller's variable: `void AddOne(int& v)`.
- Pass by `const&` for big things you only read (strings, vectors, structs).
- Small things (int, float, bool, pointers) are fine to pass by value.

Common mistakes:
- Returning a reference to a local variable: the local is gone when the function ends ("dangling reference"). Return by value instead.
- `auto x = GetRef();` makes a COPY. Use `auto& x = GetRef();` to keep the reference.

```cpp
#include <cstdio>
#include <string>
#include <vector>

void AddOne(int& value) { ++value; }                      // changes the caller's variable
size_t CountLetters(const std::string& text) { return text.size(); }   // reads only, no copy

// int& Bad() { int local = 5; return local; }            // WRONG: local dies here

int main()
{
    int score = 10;
    int& alias = score;      // alias IS score
    alias = 20;
    AddOne(score);
    std::printf("score = %d\n", score);   // 21

    std::vector<std::string> names{"ann", "bob"};
    for (auto& n : names) n[0] = static_cast<char>(n[0] - 32);   // & = change the real items
    for (const auto& n : names) std::printf("%s (%zu letters)\n", n.c_str(), CountLetters(n));

    auto copy = names[0];     // copy
    auto& ref = names[0];     // reference
    copy += "!";
    ref += "?";
    std::printf("%s %s\n", names[0].c_str(), copy.c_str());   // Ann? Ann!
    return 0;
}
```
