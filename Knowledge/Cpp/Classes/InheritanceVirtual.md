# Inheritance, virtual functions and override
tags: inheritance, virtual, override, base class, derived class, polymorphism, final, pure virtual, abstract, interface, virtual destructor, = 0
about: Base classes, interfaces and overriding functions the safe way.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `virtual` in the base lets derived classes replace the function. Write `override` in the derived class: the compiler then errors if the signature doesn't match (typo, missing const).
- `= 0` makes it pure virtual: the class is abstract (an interface) and can't be created.
- A base class used through pointers MUST have a `virtual ~Base() = default;`, or deleting via the base pointer doesn't run the derived destructor.
- Call the base version with `Base::Func();`.
- `final` stops further overriding / inheriting.

```cpp
#include <cstdio>
#include <memory>
#include <vector>

class IWeapon                                   // interface
{
public:
    virtual ~IWeapon() = default;               // REQUIRED for delete through IWeapon*
    virtual const char* Name() const = 0;       // pure virtual
    virtual int Damage() const = 0;
    virtual void Fire() { std::printf("%s fires for %d\n", Name(), Damage()); }
};

class Pistol : public IWeapon
{
public:
    const char* Name() const override { return "pistol"; }
    int Damage() const override { return 10; }
};

class Shotgun final : public IWeapon
{
public:
    const char* Name() const override { return "shotgun"; }
    int Damage() const override { return 8 * m_pellets; }
    void Fire() override
    {
        IWeapon::Fire();                        // run the base version too
        std::printf("  (%d pellets)\n", m_pellets);
    }
private:
    int m_pellets = 6;
};

int main()
{
    std::vector<std::unique_ptr<IWeapon>> weapons;
    weapons.push_back(std::make_unique<Pistol>());
    weapons.push_back(std::make_unique<Shotgun>());
    for (const auto& w : weapons) w->Fire();    // calls the right version
    return 0;
}
```
