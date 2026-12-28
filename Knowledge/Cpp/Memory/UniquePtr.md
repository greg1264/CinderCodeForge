# std::unique_ptr (one owner, deleted automatically)
tags: unique_ptr, make_unique, smart pointer, owner, ownership, new, delete, memory leak, move, reset, release, get, raii, heap
about: Own an object on the heap without ever writing delete.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `auto p = std::make_unique<T>(args);`: the object is deleted when p goes away.
- Only ONE unique_ptr owns it: you can't copy it, you `std::move` it to hand ownership over.
- `p.get()` gives a normal pointer to pass to functions that just USE it (they must not delete it or keep it longer than the owner).
- `p.reset()` deletes now. `if (p)` checks it isn't empty.
- Containers of polymorphic objects: `std::vector<std::unique_ptr<Base>>`.
- Rule: no `new`/`delete` in normal code. make_unique + unique_ptr instead.

```cpp
#include <cstdio>
#include <memory>
#include <string>
#include <vector>

struct Texture
{
    std::string path;
    explicit Texture(std::string p) : path(std::move(p)) { std::printf("load %s\n", path.c_str()); }
    ~Texture() { std::printf("free %s\n", path.c_str()); }
};

void Show(const Texture* t) { if (t) std::printf("showing %s\n", t->path.c_str()); }   // just uses it

std::unique_ptr<Texture> Load(const std::string& path) { return std::make_unique<Texture>(path); }

int main()
{
    auto tex = Load("rock.dds");
    Show(tex.get());

    std::vector<std::unique_ptr<Texture>> cache;
    cache.push_back(std::move(tex));          // ownership moves into the vector
    std::printf("tex empty now? %d\n", tex == nullptr);

    cache.push_back(std::make_unique<Texture>("grass.dds"));
    cache.erase(cache.begin());               // rock.dds freed here
    std::printf("end of main\n");
    return 0;                                 // grass.dds freed here
}
```
