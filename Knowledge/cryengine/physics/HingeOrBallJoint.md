# Tie two bodies together
tags: constraint, hinge, joint, ball joint, rope, tie, door physics, swing, chain, point constraint, world_entity
about: A joint between two physical bodies, or between a body and the world.
status: works like CRYENGINE 5.7's own default component (PointConstraint.h); not run in a game
---
```cpp
pe_action_add_constraint joint;
joint.flags = world_frames | constraint_no_tears;
joint.pt[0] = joint.pt[1] = worldPoint;                                   // where they are joined
joint.qframe[0] = joint.qframe[1] = Quat::CreateRotationV0V1(Vec3(1.0f, 0.0f, 0.0f), axis);
joint.xlimits[0] = DEG2RAD(0.0f);                                          // turning round the axis
joint.xlimits[1] = DEG2RAD(110.0f);
joint.yzlimits[0] = 0.0f;
joint.yzlimits[1] = 0.0f;                                                  // 0 = no bending: a hinge
joint.damping = 0.1f;
joint.pBuddy = pOther != nullptr ? pOther : WORLD_ENTITY;
m_constraintId = pBody->Action(&joint);
```

- The first body must be rigid (PE_RIGID, PE_ARTICULATED or PE_WHEELEDVEHICLE). Swap the two when it isn't.
- xlimits with min >= max locks that axis completely.
- Without `constraint_no_tears` a hard enough pull breaks it. That can be exactly what you want.
- For joints placed by hand use the ready-made Point, Line and Plane Constraint components.
