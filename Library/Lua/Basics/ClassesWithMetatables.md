# Lua: a class (objects, methods, inheritance)
tags: lua, class, object, metatable, setmetatable, __index, self, colon, inheritance, constructor, new
about: The usual way to make a class in Lua 5.1, with a constructor, methods and a child class.
status: tested (Lua 5.1)
---
- A class is a table; objects look things up in it through `__index`.
- `function Animal:Hurt(n)` gets the object as `self`. Call it with the colon too: `fox:Hurt(5)`.
- `fox.Hurt(5)` is the classic mistake: then `self` is 5.
- Tables made in the class are shared by every object: make per-object tables in `new`.

```lua
-- Animal.lua
local Animal = {}
Animal.__index = Animal

function Animal.new(name, health)
    local self = setmetatable({}, Animal)
    self.name = name
    self.health = health or 100
    self.targets = {}                  -- its own table, not shared
    return self
end

function Animal:Hurt(damage)
    self.health = math.max(0, self.health - damage)
    return self.health == 0            -- true when it died
end

-- child class
local Wolf = setmetatable({}, { __index = Animal })
Wolf.__index = Wolf

function Wolf.new(name)
    local self = Animal.new(name, 80)
    return setmetatable(self, Wolf)
end

function Wolf:Howl()
    return self.name .. " howls"
end

local w = Wolf.new("Grey")
assert(w:Howl() == "Grey howls")
assert(w:Hurt(30) == false and w.health == 50)
assert(w:Hurt(60) == true)
```
