# A member has garbage in the constructor
tags: initializer list, member order, uninitialized, wreorder, constructor, static initialization, global object, garbage value, default member
about: Members are set in the order they are declared, and globals in no order you can rely on.
status: compiled and checked with g++ 13 -Wall -Wextra
---
```cpp
class CGrid
{
public:
	CGrid(int width, int height)
		: m_width(width), m_height(height), m_cells(static_cast<size_t>(width) * height) {}   // use the parameters

	int Count() const { return static_cast<int>(m_cells.size()); }

private:
	int m_width = 0;                      // a default here covers every constructor
	int m_height = 0;
	std::vector<int> m_cells;             // set last, because it is declared last
	bool m_dirty = false;
};

std::vector<std::string>& Listeners()     // a global that exists when it is first needed
{
	static std::vector<std::string> list;
	return list;
}
```

- `m_cells(m_width * m_height)` with m_cells declared first reads two members that aren't set yet.
- An int member without a value is random, not 0. In the debug build it looks the same every time, in release it doesn't.
- Global objects in different .cpp files are made in any order. One that uses another in its constructor crashes at the start, in some builds. The function above avoids it.
- The other way round at the end: something may still use the list after it was destroyed. For listeners `static auto* pList = new ...;` that is never deleted is a common way out.
