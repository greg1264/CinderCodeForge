# const, constexpr and read-only values
tags: const, constexpr, read only, constant, immutable, const reference, const member function, static constexpr
about: Make values and functions read-only so the compiler catches accidental changes.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `const int x = 5;` can't be changed after it is set.
- `constexpr` = known while compiling (array sizes, template arguments, switch cases).
- `const T&` parameter: pass big objects without copying and promise not to change them.
- A member function marked `const` (after the brackets) promises not to change the object. Only const functions can be called on a const object.
- Class constants: `static constexpr int MaxItems = 16;` inside the class.

Common mistakes:
- Forgetting `const` on a getter, then "cannot convert 'this' pointer from 'const X' to 'X&'" (MSVC C2662) when calling it on a const object.

```cpp
#include <cstdio>
#include <string>

constexpr int GridSize = 4;          // compile-time constant
constexpr int Square(int v) { return v * v; }

class Player
{
public:
    static constexpr int MaxHealth = 100;

    explicit Player(std::string name) : m_name(std::move(name)) {}

    const std::string& GetName() const { return m_name; }   // const: doesn't change the player
    int  GetHealth() const { return m_health; }
    void Damage(int amount) { m_health -= amount; if (m_health < 0) m_health = 0; }

private:
    std::string m_name;
    int m_health = MaxHealth;
};

void Print(const Player& p)          // const&: no copy, can't change p
{
    std::printf("%s has %d hp\n", p.GetName().c_str(), p.GetHealth());
}

int main()
{
    int cells[GridSize * GridSize] = {};          // constexpr works as an array size
    static_assert(Square(3) == 9, "computed while compiling");

    Player p("Ana");
    p.Damage(30);
    Print(p);

    const Player boss("Boss");
    Print(boss);          // fine: Print only calls const functions
    // boss.Damage(5);    // error: boss is const

    std::printf("cells: %zu\n", sizeof(cells) / sizeof(cells[0]));
    return 0;
}
```
