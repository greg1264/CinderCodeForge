# if / else, switch and the ternary operator
tags: if, else, else if, switch, case, break, fallthrough, ternary, ?:, condition, comparison, logical and or not, &&, ||
about: Choosing between paths, and the classic switch mistakes.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `&&` and `||` stop early: `if (p && p->alive)` is safe even when p is null.
- `switch` works on ints, chars and enums (not strings). Every `case` needs `break;` unless you WANT to fall into the next.
- Declaring a variable inside a case needs braces: `case 1: { int x = 0; ... break; }` (otherwise C2360).
- `cond ? a : b` for short value choices.
- `if (int n = Count(); n > 0)` declares a variable that only lives in the if (C++17).

Common mistakes:
- `if (x = 5)` assigns instead of compares. Use `==`.
- Comparing floats with `==`: see the float comparison entry.

```cpp
#include <cstdio>

int Count() { return 3; }

const char* Grade(int score)
{
    if (score >= 90)      return "A";
    else if (score >= 75) return "B";
    else                  return "C";
}

int main()
{
    int key = 2;
    switch (key)
    {
    case 1:
        std::printf("one\n");
        break;
    case 2:
    {
        int doubled = key * 2;             // braces: variable inside a case
        std::printf("two -> %d\n", doubled);
        break;
    }
    default:
        std::printf("other\n");
        break;
    }

    int hp = 0;
    const char* state = hp > 0 ? "alive" : "dead";
    std::printf("%s %s\n", Grade(80), state);

    if (int n = Count(); n > 0)           // n only exists inside this if/else
        std::printf("count %d\n", n);
    return 0;
}
```
