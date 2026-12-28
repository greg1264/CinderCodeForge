# Lua: tables, lists and loops
tags: lua, table, list, array, pairs, ipairs, for, loop, insert, remove, sort, length, count
about: How Lua 5.1 lists and tables work: add, remove safely, sort, count, loop.
status: tested (Lua 5.1)
---
- One type does it all: a table is a list (`t[1]`, `t[2]`...) and a dictionary (`t.name`).
- Lists start at **1**. `#t` is the length of a list without holes.
- `ipairs` goes 1, 2, 3... in order. `pairs` visits everything, in no fixed order.
- Removing while looping: go **backwards**, or items are skipped.
- `#t` doesn't count named keys: count them with `pairs`.

```lua
-- TablesAndLoops.lua
local names = { "door", "lamp", "crate" }
table.insert(names, "barrel")          -- at the end
table.insert(names, 1, "gate")         -- at the front

for i, name in ipairs(names) do
    print(i, name)
end

-- remove every name that starts with "c": backwards
for i = #names, 1, -1 do
    if names[i]:sub(1, 1) == "c" then
        table.remove(names, i)
    end
end
assert(#names == 4)

-- a dictionary, sorted by its values
local health = { fox = 30, bear = 200, rabbit = 10 }
local order = {}
for animal in pairs(health) do
    order[#order + 1] = animal
end
table.sort(order, function(a, b) return health[a] < health[b] end)
assert(table.concat(order, ",") == "rabbit,fox,bear")

health.fox = nil                       -- removes the entry
local count = 0
for _ in pairs(health) do count = count + 1 end
assert(count == 2)
```
