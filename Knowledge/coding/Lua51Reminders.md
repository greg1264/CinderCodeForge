# Lua 5.1: what is different (for code from the internet)
tags: lua, lua 5.1, luajit, goto, continue, unpack, integer division, bit, operator, version, syntax error, utf8
about: Things from newer Lua, LuaJIT or other languages that Lua 5.1 refuses, and what to write instead.
status: tested (Lua 5.1)
---
| Not in 5.1 | Write |
|---|---|
| `x += 1` | `x = x + 1` |
| `a != b` | `a ~= b` |
| `a && b`, `!a` | `a and b`, `not a` |
| `continue`, `goto next` | put the rest in `if ... then ... end` |
| `7 // 2` | `math.floor(7 / 2)` |
| `a & b`, `a << 2` | no bit operators: use arithmetic, or the engine's own function if it has one |
| `table.unpack(t)` | `unpack(t)` |
| `table.pack(...)` | `{ n = select("#", ...), ... }` |
| `local x <const> = 1` | `local x = 1` |
| `// comment` | `-- comment` |

- Only `nil` and `false` are false: `if count then` is true for 0. Write `if count > 0 then`.
- `a and b or c` gives c when b is false or nil: use a real `if` then.
- A variable without `local` is global: a typo makes a new global, silently.
- `"10" + 5` is 15 but `"10" == 10` is false: use `tonumber`.
- The self-check runs a real 5.1 syntax check: it finds all of the table above, but not a function that doesn't exist.
