# . or : in function calls
tags: self, colon, dot, method, self is nil, attempt to index local self, object, class, setmetatable, __index
about: What the colon does, and a small class with it.
status: compiled and checked with Lua 5.1
---
`door:Open(2)` is short for `door.Open(door, 2)`. The colon hands over the object as `self`.

```lua
local Door = {}
Door.__index = Door

function Door.new(speed)                        -- no object yet: a dot
	return setmetatable({ speed = speed, angle = 0 }, Door)
end

function Door:Open(seconds)                     -- self is there by itself
	self.angle = math.min(90, self.angle + self.speed * seconds)
	return self.angle
end

local door = Door.new(30)
door:Open(2)
```

- `door.Open(2)` puts 2 into self: "attempt to index local 'self' (a number value)".
- A callback loses self. Wrap it: `timer(function() door:Open(1) end)`.
- Tables in the class itself (`Door.items = {}`) are shared by all doors. Create them in new().
- Without `Door.__index = Door` the methods aren't found on the object.
