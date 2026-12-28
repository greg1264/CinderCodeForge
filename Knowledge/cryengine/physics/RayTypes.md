# What a ray can hit: the ent_ and rwi_ flags
tags: ray flags, ent_all, ent_static, ent_terrain, ent_living, rwi_stop_at_pierceable, rwi_colltype_any, pierceable, glass, leaves, ray goes through
about: Pick the right flags so the ray hits walls, people or water and nothing else.
status: names checked against the CRYENGINE 5.7 headers (physinterface.h); written for this note, not run in a game
---
| Want | Object types |
|---|---|
| everything solid | `ent_all` |
| walls and ground only | `ent_static \| ent_terrain` |
| loose objects | `ent_rigid \| ent_sleeping_rigid` |
| characters | `ent_living` |
| water surface | add `ent_water` |

| Flag | Meaning |
|---|---|
| `rwi_stop_at_pierceable` | stop at the first thing, also glass and leaves |
| `rwi_colltype_any(a \| b)` | hit parts that have any of these collision types |
| `rwi_ignore_back_faces` | don't hit a wall from behind |

- A sleeping body is a different type from a moving one. `ent_rigid` alone misses every crate that lies still.
- Player capsules have `geom_colltype_player`; a plain ray (geom_colltype_ray) flies through them.
- "Everything" for shots: `rwi_colltype_any(geom_colltype_ray | geom_colltype0 | geom_colltype_player)`.
- The flag is a function with brackets when you name types. `rwi_colltype_any` alone is just a bit.
