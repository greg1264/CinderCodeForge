# Deleting through a base class
tags: virtual destructor, base class, delete, leak, override, slicing, interface, inheritance, polymorphism, final
about: An interface needs a virtual destructor, overrides need "override", and copies slice.
status: compiled and checked with g++ 13
---
```cpp
struct IWeapon
{
	virtual ~IWeapon() = default;              // without it only half of the object is destroyed
	virtual void Fire() = 0;
};

struct SBow final : IWeapon
{
	void Fire() override { ++shots; }          // a typo in the name is an error now, not a new function
	int shots = 0;
};

std::vector<std::unique_ptr<IWeapon>> weapons;  // pointers: a vector<Base> would cut the objects down
```

- Without `override` a changed parameter in the base makes your function a different one. It is simply never called, with no error.
- `const` belongs to the signature: `void Draw() const` and `void Draw()` are two functions.
- Passing by value (`void Use(IWeapon w)`) copies only the base part. Pass references or pointers.
- Never call a virtual function in a constructor. The derived part doesn't exist yet, so the base version runs.
