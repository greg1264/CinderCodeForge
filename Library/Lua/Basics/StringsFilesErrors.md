# Lua: text, files and errors
tags: lua, string, format, gsub, match, split, pattern, file, io.open, read, write, pcall, error, tonumber
about: Split and format text, read and write a file safely, and catch errors in Lua 5.1.
status: tested (Lua 5.1)
---
- Lua patterns aren't regex: `%d` digit, `%s` space, `%a` letter, `%.` a real dot, `-` shortest match. There is no `|`.
- `gsub` returns two values: put it in ( ) when only the text should be passed on.
- `io.open` returns `nil, message` when it fails: check it, always close the file.
- `pcall(f, ...)` runs f and returns `false, message` instead of stopping the script.
- These are plain Lua 5.1. In the game use the engine's own functions for game files, not `io`.

```lua
-- StringsFilesErrors.lua
local function Split(text, sep)
    local parts = {}
    for part in (text .. sep):gmatch("(.-)" .. sep:gsub("%p", "%%%0")) do
        parts[#parts + 1] = part
    end
    return parts
end
local p = Split("10,20,,40", ",")
assert(#p == 4 and p[3] == "")

assert(string.format("%s: %d hp, %.1f m", "fox", 30, 2.345) == "fox: 30 hp, 2.3 m")
local key, value = ("speed = 4.5"):match("^(%w+)%s*=%s*(.-)$")
assert(key == "speed" and tonumber(value) == 4.5)
assert((("  hi  "):gsub("^%s+", ""):gsub("%s+$", "")) == "hi")

local path = os.tmpname()
local file, why = io.open(path, "w")
if not file then error("can't write " .. path .. ": " .. why) end
file:write("one\n", "two\n")
file:close()

local lines = {}
for line in io.lines(path) do lines[#lines + 1] = line end
assert(#lines == 2)
os.remove(path)

local ok, message = pcall(function() error("no target") end)
assert(ok == false and message:find("no target"))
```
