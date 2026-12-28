# std::shared_ptr and std::weak_ptr
tags: shared_ptr, weak_ptr, make_shared, reference count, use_count, lock, expired, shared ownership, circular reference, cycle, observer
about: Shared ownership (rarely needed) and safe 'maybe still alive' pointers.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::shared_ptr`: several owners, deleted when the LAST one goes. Slower than unique_ptr; use only when ownership is really shared.
- `std::weak_ptr`: watches a shared_ptr without keeping it alive. `if (auto p = weak.lock())` gives a shared_ptr or null if it's gone.
- Two objects holding shared_ptrs to each other never get freed (a cycle): make one side weak_ptr.
- Prefer unique_ptr. Reach for shared_ptr when you can't say who should own it.

```cpp
#include <cstdio>
#include <memory>
#include <vector>

struct Target
{
    int id;
    explicit Target(int i) : id(i) {}
    ~Target() { std::printf("target %d gone\n", id); }
};

struct Turret
{
    std::weak_ptr<Target> aim;                  // doesn't keep the target alive
    void Update() const
    {
        if (auto t = aim.lock()) std::printf("aiming at %d\n", t->id);
        else                     std::printf("target lost\n");
    }
};

int main()
{
    std::vector<std::shared_ptr<Target>> world;
    world.push_back(std::make_shared<Target>(1));

    Turret turret;
    turret.aim = world[0];
    turret.Update();
    std::printf("owners: %ld\n", world[0].use_count());

    world.clear();                              // last owner gone -> target deleted
    turret.Update();
    return 0;
}
```
