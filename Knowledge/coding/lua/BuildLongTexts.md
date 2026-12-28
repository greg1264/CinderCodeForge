# Joining many texts is slow
tags: string, concatenation, table.concat, slow, performance, gsub, format, pattern, garbage, long text, split
about: Collect the parts in a table, and the pattern characters that need a %.
status: compiled and checked with Lua 5.1
---
```lua
local parts = {}
for i = 1, 1000 do parts[#parts + 1] = "line " .. i end
local text = table.concat(parts, "\n")              -- once, instead of 1000 times text = text .. line

local function split(value, separator)
	local result = {}
	for piece in (value .. separator):gmatch("(.-)" .. separator:gsub("%p", "%%%0")) do
		result[#result + 1] = piece
	end
	return result
end

local clean = ("  hello  "):match("^%s*(.-)%s*$")    -- trim
local shown = string.format("%.2f km", 3.14159)
```

- Every `..` makes a new string. A thousand of them copy the text a thousand times.
- `( ) . % + - * ? [ ^ $` are special in patterns. Put a % in front: "%." is a dot.
- Lua patterns are no regular expressions: no `|`, no `{2,3}`.
- `gsub` returns two values, the text and the number of changes. Brackets round the call keep only the first: `(s:gsub("a", "b"))`.
- In a % replacement text a percent sign is written `%%`.
