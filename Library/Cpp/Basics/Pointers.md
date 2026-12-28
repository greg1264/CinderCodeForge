# Pointers (*), nullptr and ->
tags: pointer, *, ->, nullptr, null, address, &, dereference, raw pointer, null check, pointer to object
about: A pointer holds an address. It can be empty (nullptr), so always check before using it.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `T* p = &x;` stores where `x` lives. `*p` is the value, `p->member` uses a member.
- `nullptr` means "points at nothing". Using a null pointer crashes, so check `if (p)` first.
- Pointers can be changed to point somewhere else (references can't).
- Engines hand you pointers a lot (`IEntity*`, `ICharacterInstance*`): treat every one as possibly null.
- Don't `new`/`delete` yourself in normal code: see the unique_ptr entry.

Common mistakes:
- Keeping a pointer to something that was destroyed (dangling pointer). Crashes later, far from the real bug.
- `int* a, b;` makes only `a` a pointer. Declare one per line.

```cpp
#include <cstdio>

struct Enemy
{
    int health = 50;
    void Hit(int dmg) { health -= dmg; }
};

Enemy* FindEnemy(Enemy* list, int count, int minHealth)
{
    for (int i = 0; i < count; ++i)
        if (list[i].health >= minHealth) return &list[i];
    return nullptr;                 // nothing found
}

int main()
{
    int x = 5;
    int* p = &x;                    // p holds the address of x
    *p = 7;                         // change x through p
    std::printf("x = %d\n", x);

    Enemy enemies[3];
    enemies[1].health = 90;

    if (Enemy* strong = FindEnemy(enemies, 3, 80))   // check before use
    {
        strong->Hit(25);            // -> = member through a pointer
        std::printf("strong enemy now %d\n", strong->health);
    }

    Enemy* none = FindEnemy(enemies, 3, 1000);
    if (!none) std::printf("no enemy that strong\n");
    return 0;
}
```
