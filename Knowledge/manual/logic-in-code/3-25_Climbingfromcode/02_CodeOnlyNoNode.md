# 3.25 Climbing from code: Code only: no node
tags: climbing, from, code, logic-in-code, svfire, manual, cryengine
about: These are public, so C++ can call them, but no node runs them.
status: reference (svfire manual v48)
---
### Code only: no node
These are public, so C++ can call them, but no node runs them.

| C++ | What it does |
| --- | --- |
| `static const std::vector<CClimbPointComponent*>&` `CClimbPointComponent::GetAll();` | Every Climb Point that exists right now. |
| `static CClimbPointComponent*` `CClimbPointComponent::Find(EntityId entityId);` | The Climb Point on that entity, or nullptr. |
| `Matrix34 GetFrame() const;` `Vec3 ToLocal(const Vec3& world) const;` `Vec3 ToWorld(const Vec3& local) const;` | The point's frame: origin and yaw only, so a tilted entity still climbs upright. ToWorld turns an offset into a world position. |
| `Quat GetFacing() const;` | The rotation of a climber facing into the wall. |
| `float GetHalfWidth() const;` `float GetLowestFeetZ() const;` | Half of Width. The lowest the feet go on a ladder, or the hang height on a ledge. |
