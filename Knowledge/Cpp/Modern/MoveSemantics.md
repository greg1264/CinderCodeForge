# Move semantics and std::move
tags: move, std::move, rvalue, &&, move constructor, steal, avoid copy, emplace, return by value, copy elision, NRVO
about: Hand big objects over instead of copying them.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::move(x)` says "you may take x's insides". After that, x is valid but empty-ish: don't read it, only assign to it or let it die.
- Returning a local by value (`return result;`) is already cheap: don't write `return std::move(result);` (it can prevent an optimisation).
- Constructor parameters you store: take by value, then `std::move` into the member.
- `push_back(std::move(bigString))` moves instead of copying.
- unique_ptr can only be moved, never copied.

```cpp
#include <cstdio>
#include <string>
#include <utility>
#include <vector>

class Message
{
public:
    explicit Message(std::string text) : m_text(std::move(text)) {}   // by value + move
    const std::string& Text() const { return m_text; }
private:
    std::string m_text;
};

std::vector<int> MakeBig()
{
    std::vector<int> result(100000, 1);
    return result;                         // no copy, no std::move needed
}

int main()
{
    std::string line(50, 'x');
    std::vector<std::string> log;
    log.push_back(line);                   // copy: line still has its text
    log.push_back(std::move(line));        // move: line's text is taken
    std::printf("line now has %zu chars (don't use it)\n", line.size());

    Message m(std::string(20, 'y'));
    auto big = MakeBig();
    std::printf("%zu %zu %zu\n", log.size(), m.Text().size(), big.size());
    return 0;
}
```
