# Classes: members, constructors, initializer lists
tags: class, struct, constructor, initializer list, member, m_, public, private, this, explicit, default member initializer, getter, setter
about: The shape of a normal class and how to set it up correctly.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `struct` = members public by default (plain data). `class` = private by default (has rules to protect).
- Give members default values where they are declared: `int m_hp = 100;`.
- Constructor initializer list `: m_name(name), m_hp(hp)` sets members BEFORE the body runs (required for const and reference members).
- Members are initialized in the order they are DECLARED, not the order in the list.
- Mark one-argument constructors `explicit` to stop surprise conversions.

```cpp
#include <cstdio>
#include <string>

struct Vec2 { float x = 0.0f, y = 0.0f; };      // plain data

class Door
{
public:
    Door() = default;                                         // uses the default values below
    explicit Door(std::string name, bool locked = false)
        : m_name(std::move(name)), m_locked(locked) {}

    bool TryOpen()
    {
        if (m_locked) return false;
        m_open = true;
        return true;
    }
    void Unlock() { m_locked = false; }
    bool IsOpen() const { return m_open; }
    const std::string& GetName() const { return m_name; }

private:
    std::string m_name = "door";
    bool m_locked = false;
    bool m_open = false;
    Vec2 m_pos;                                                // also gets its defaults
};

int main()
{
    Door front("front", true);
    std::printf("%s opened? %d\n", front.GetName().c_str(), front.TryOpen());
    front.Unlock();
    std::printf("%s opened? %d\n", front.GetName().c_str(), front.TryOpen());

    Door plain;
    std::printf("%s open? %d\n", plain.GetName().c_str(), plain.IsOpen());
    return 0;
}
```
