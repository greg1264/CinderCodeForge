# Tables: from 1, and # with holes
tags: lua, table, index, length operator, nil, hole, array, ipairs, pairs, table.remove, loop, count
about: Counting from 1, what # really tells, and removing in a loop.
status: compiled and checked with Lua 5.1
---
```lua
local list = { "a", "b", "c" }
for i = 1, #list do assert(list[i] ~= nil) end

for i = #list, 1, -1 do                       -- backwards, because the rest moves up
	if list[i] == "b" then table.remove(list, i) end
end

local byName = { sword = 3, bow = 1 }          -- # is 0 here
local count = 0
for name, amount in pairs(byName) do count = count + 1 end
```

- `list[0]` is nil. The first element is 1.
- After `list[2] = nil` the length is undefined: # may say 1 or 3. Use table.remove, or keep a count of your own.
- ipairs stops at the first nil. pairs visits everything, in no fixed order.
- Don't add new keys to a table while pairs runs over it. Setting existing ones to nil is allowed.
- `a = b` doesn't copy a table. Both names mean the same one.
