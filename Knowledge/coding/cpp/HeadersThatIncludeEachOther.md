# "Undefined class" although the header is included
tags: circular include, forward declaration, undefined class, c2027, c2143, include order, pragma once, header, incomplete type
about: Break a circle of headers with a forward declaration.
status: compiled and checked with g++ 13
---
A.h includes B.h and B.h includes A.h. #pragma once stops the second round, so one of the two sees nothing of the other.

```cpp
// Turret.h
#pragma once
class CGun;                               // enough for pointers and references

class CTurret
{
public:
	CTurret();
	~CTurret();                           // written in the .cpp, where CGun is known
	int Shots() const;

private:
	std::unique_ptr<CGun> m_gun;
};

// Turret.cpp
// #include "Turret.h"
// #include "Gun.h"                       // here the whole class is needed
class CGun { public: int shots = 3; };
CTurret::CTurret() : m_gun(std::make_unique<CGun>()) {}
CTurret::~CTurret() = default;
int CTurret::Shots() const { return m_gun->shots; }
```

- A forward declaration is enough for `CGun*`, `CGun&` and function parameters. Members by value, base classes and calls into it need the header.
- unique_ptr of a forward declared class: the destructor must be in the .cpp ("can't delete an incomplete type").
- Say class or struct the same way in both places.
- In CRYENGINE files `#include "StdAfx.h"` comes first in every .cpp, and never in a header.
