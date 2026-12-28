# std::vector — the default list
tags: vector, std::vector, list, array, dynamic array, push_back, emplace_back, size, resize, reserve, clear, back, front, insert, at, index, out of range
about: Make a list that grows, add items, read them, and keep it fast.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::vector<T>` is the list to use by default.
- Add: `push_back(x)` (copy/move in) or `emplace_back(args...)` (build in place).
- `v[i]` doesn't check the index; `v.at(i)` throws on a bad index. Check `i < v.size()` yourself in hot code.
- `reserve(n)` when you know roughly how many: avoids repeated re-allocation.
- `back()`/`front()` on an empty vector crash: check `empty()` first.
- Adding items can MOVE all items to new memory: pointers/references/iterators to elements become invalid.

```cpp
#include <cstdio>
#include <string>
#include <vector>

struct Item
{
    std::string name;
    int count;
    Item(std::string n, int c) : name(std::move(n)), count(c) {}
};

int main()
{
    std::vector<int> numbers;
    numbers.reserve(10);
    for (int i = 0; i < 5; ++i) numbers.push_back(i * i);

    std::vector<Item> items;
    items.emplace_back("arrow", 20);           // built inside the vector
    items.push_back(Item("bow", 1));

    numbers.insert(numbers.begin(), -1);       // at the front (slow on big vectors)
    numbers.pop_back();                        // remove last

    if (!numbers.empty())
        std::printf("first %d last %d size %zu\n", numbers.front(), numbers.back(), numbers.size());

    size_t i = 10;
    if (i < numbers.size()) std::printf("%d\n", numbers[i]);
    else                    std::printf("index %zu is out of range\n", i);

    for (const auto& it : items) std::printf("%s x%d\n", it.name.c_str(), it.count);

    std::vector<float> grid(4, 0.5f);           // 4 items, all 0.5
    grid.resize(6);                            // new items are 0
    std::printf("grid size %zu, last %.1f\n", grid.size(), grid.back());
    return 0;
}
```
