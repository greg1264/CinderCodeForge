# static members, static functions and singletons
tags: static, static member, static function, class variable, counter, singleton, instance, global, static local, inline static
about: Data and functions that belong to the class, not to one object.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `static int s_count;` is shared by every object. In C++17 write `inline static int s_count = 0;` inside the class (no separate .cpp line needed).
- Static functions have no `this`: call them as `Class::Func()`.
- A static local variable (`static Settings s;` inside a function) is created once, the first time, and is thread-safe. It's the simplest singleton.
- Globals and singletons make code hard to test: use them for true one-per-program things only.

```cpp
#include <cstdio>
#include <string>

class Enemy
{
public:
    Enemy() { ++s_alive; ++s_created; }
    ~Enemy() { --s_alive; }
    static int Alive() { return s_alive; }
    static int Created() { return s_created; }

private:
    inline static int s_alive = 0;      // C++17: defined right here
    inline static int s_created = 0;
};

class Settings
{
public:
    static Settings& Get()
    {
        static Settings instance;        // made once, on first call
        return instance;
    }
    float volume = 0.8f;
    std::string language = "en";

private:
    Settings() = default;
};

int main()
{
    {
        Enemy a, b, c;
        std::printf("alive %d\n", Enemy::Alive());
    }
    std::printf("alive %d, ever made %d\n", Enemy::Alive(), Enemy::Created());

    Settings::Get().volume = 0.5f;
    std::printf("volume %.1f lang %s\n", Settings::Get().volume, Settings::Get().language.c_str());
    return 0;
}
```
