# Forgotten "local": values change by themselves
tags: local, global, scope, upvalue, shadow, variable changes, leak, closure, loop variable, strict
about: A variable without local belongs to the whole program.
status: compiled and checked with Lua 5.1
---
```lua
local count = 0                              -- this file only
local function add(amount)
	local total = count + amount             -- this call only
	count = total
	return total
end

local actions = {}
for i = 1, 3 do
	actions[i] = function() return i end     -- each one keeps its own i
end
```

- `total = count + amount` without local overwrites a `total` in any other script. The bug shows up somewhere else.
- A local function must stand above the place that uses it. For two that call each other: `local b` first, then `b = function() ... end`.
- `local x = x or 5` is a fine way to take over a global once.
- Finding them: `luac -l file.lua | grep SETGLOBAL` lists every global that is written.
- At most 200 locals per function.
