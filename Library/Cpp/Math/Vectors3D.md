# 3D vector math: length, normalize, dot, cross, distance
tags: vec3, vector math, 3d math, length, normalize, dot product, cross product, distance, direction, angle between, Vec3, magnitude
about: The 3D math used in gameplay: directions, distances, facing checks.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Direction from A to B: `(B - A).Normalized()`. Distance: `(B - A).Length()`.
- Compare distances squared (`LengthSq() < r*r`) to skip the slow sqrt.
- Dot of two normalized vectors = cos(angle): 1 same way, 0 at 90 degrees, -1 opposite. "Is target in front?" = dot > 0.
- Cross gives a vector perpendicular to both (e.g. a surface normal, or "is it left or right").
- Normalizing a zero vector divides by zero: check the length first.
- CRYENGINE already has Vec3 with these (`GetLength()`, `GetNormalized()`, `Dot`, `Cross`); this shows what they do.

```cpp
#include <cmath>
#include <cstdio>

struct V3
{
    float x = 0, y = 0, z = 0;
    V3 operator-(const V3& o) const { return {x - o.x, y - o.y, z - o.z}; }
    V3 operator*(float s) const { return {x * s, y * s, z * s}; }
    float Dot(const V3& o) const { return x * o.x + y * o.y + z * o.z; }
    V3 Cross(const V3& o) const { return {y * o.z - z * o.y, z * o.x - x * o.z, x * o.y - y * o.x}; }
    float LengthSq() const { return Dot(*this); }
    float Length() const { return std::sqrt(LengthSq()); }
    V3 Normalized() const { float l = Length(); return l > 1e-6f ? *this * (1.0f / l) : V3{}; }
};

int main()
{
    V3 player{0, 0, 0}, forward{0, 1, 0};
    V3 enemy{3, 4, 0};

    V3 toEnemy = enemy - player;
    float dist = toEnemy.Length();
    V3 dir = toEnemy.Normalized();
    float facing = forward.Dot(dir);                       // > 0 = in front
    float angleDeg = std::acos(facing) * 180.0f / 3.14159265f;
    bool inRange = toEnemy.LengthSq() < 10.0f * 10.0f;     // no sqrt needed
    float side = forward.Cross(dir).z;                     // < 0 = to the right (z up)

    std::printf("dist %.1f, in front %d, angle %.0f, in range %d, %s\n",
                dist, facing > 0, angleDeg, inRange, side < 0 ? "right" : "left");
    return 0;
}
```
