# Copying, moving and the rule of 0/3/5
tags: copy constructor, copy assignment, move constructor, move assignment, rule of three, rule of five, rule of zero, = delete, = default, noncopyable, deep copy
about: When you need to write copy/move functions (almost never) and how to forbid copying.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Rule of 0: if your members are std::string, std::vector, unique_ptr..., write NONE of destructor/copy/move. The compiler-made ones are correct.
- Rule of 3/5: if you write a destructor that frees something (raw new, file handle), you must also handle copy (and move), or two objects free the same thing.
- Forbid copying: `X(const X&) = delete; X& operator=(const X&) = delete;`.
- A class with a unique_ptr member is automatically move-only.

```cpp
#include <cstdio>
#include <memory>
#include <string>
#include <vector>

struct Inventory                     // rule of 0: nothing to write, copies work
{
    std::string owner;
    std::vector<int> items;
};

class FileHandle                     // owns a resource: forbid copy, allow move
{
public:
    explicit FileHandle(const char* path) : m_file(std::fopen(path, "w")) {}
    ~FileHandle() { if (m_file) std::fclose(m_file); }

    FileHandle(const FileHandle&) = delete;
    FileHandle& operator=(const FileHandle&) = delete;

    FileHandle(FileHandle&& other) noexcept : m_file(other.m_file) { other.m_file = nullptr; }
    FileHandle& operator=(FileHandle&& other) noexcept
    {
        if (this != &other)
        {
            if (m_file) std::fclose(m_file);
            m_file = other.m_file;
            other.m_file = nullptr;
        }
        return *this;
    }

    bool IsOpen() const { return m_file != nullptr; }

private:
    std::FILE* m_file = nullptr;
};

int main()
{
    Inventory a{"ana", {1, 2}};
    Inventory b = a;                 // real copy
    b.items.push_back(3);
    std::printf("a has %zu, b has %zu\n", a.items.size(), b.items.size());

    FileHandle f("rule_test.txt");
    // FileHandle g = f;             // error: copy is deleted
    FileHandle g = std::move(f);     // ownership moves to g
    std::printf("f open %d, g open %d\n", f.IsOpen(), g.IsOpen());
    std::remove("rule_test.txt");
    return 0;
}
```
