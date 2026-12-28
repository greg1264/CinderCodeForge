# Operator overloading (+, ==, <, [])
tags: operator, overloading, operator+, operator==, operator<, operator[], vector math, compare, equality, sort by operator
about: Make your own types work with + == < [] like built-in ones.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Write operators that READ as members marked `const`, or as free functions.
- `+=` changes the object and returns `*this` by reference; `+` returns a new value (often written using `+=`).
- `==` and `<` let your type be compared, sorted and used as a std::map key (needs `<`) or with std::find (needs `==`).
- `[]` usually comes in two versions: const (read) and non-const (write).
- Only overload when the meaning is obvious. `+` on vectors yes, `+` on "player" no.

```cpp
#include <algorithm>
#include <cmath>
#include <cstdio>
#include <vector>

struct Vec3
{
    float x = 0, y = 0, z = 0;

    Vec3& operator+=(const Vec3& o) { x += o.x; y += o.y; z += o.z; return *this; }
    Vec3 operator+(const Vec3& o) const { Vec3 r = *this; r += o; return r; }
    Vec3 operator*(float s) const { return {x * s, y * s, z * s}; }
    bool operator==(const Vec3& o) const { return x == o.x && y == o.y && z == o.z; }
    float Length() const { return std::sqrt(x * x + y * y + z * z); }
};

struct Score
{
    int points; const char* name;
    bool operator<(const Score& o) const { return points > o.points; }   // "<" here = ranks higher
};

class Grid
{
public:
    Grid(int w, int h) : m_w(w), m_cells(static_cast<size_t>(w * h), 0) {}
    int& operator()(int x, int y) { return m_cells[static_cast<size_t>(y * m_w + x)]; }
    int  operator()(int x, int y) const { return m_cells[static_cast<size_t>(y * m_w + x)]; }
private:
    int m_w;
    std::vector<int> m_cells;
};

int main()
{
    Vec3 a{1, 2, 2}, b{1, 0, 0};
    Vec3 c = a + b * 2.0f;
    std::printf("c=(%.0f,%.0f,%.0f) len(a)=%.0f same=%d\n", c.x, c.y, c.z, a.Length(), a == Vec3{1, 2, 2});

    std::vector<Score> board{{10, "ann"}, {30, "bob"}, {20, "cid"}};
    std::sort(board.begin(), board.end());
    std::printf("top: %s\n", board[0].name);

    Grid g(3, 3);
    g(1, 2) = 7;
    std::printf("cell %d\n", g(1, 2));
    return 0;
}
```
