# attempt to index a nil value
tags: nil, attempt to index, attempt to call, attempt to concatenate, global, undefined variable, or default, and, guard, typo
about: Read the error, guard the chain, and give defaults without breaking false.
status: compiled and checked with Lua 5.1
---
```lua
local door = entity.Properties and entity.Properties.Door
local speed = door and door.speed or 1                     -- 1 when anything is missing

local function open(options)
	options = options or {}
	local silent = options.silent
	if silent == nil then silent = true end                 -- "options.silent or true" is always true
	return "open" .. tostring(options.name), silent
end
```

| Message | Meaning |
|---|---|
| attempt to index a nil value (field 'Door') | what stands **before** the dot or bracket is nil |
| attempt to call a nil value (method 'Open') | the function doesn't exist: typo, or . and : mixed up |
| attempt to concatenate a nil value | use tostring(x) |

- A typo in a variable name is no error: it is a new global with the value nil.
- 0 and "" are true in Lua. Only nil and false are false.
- pcall catches the error and returns false and the text. Use it round foreign code, not to hide your own mistakes.
