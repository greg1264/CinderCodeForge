# Lua entity script: sample (CRYENGINE)
tags: lua, cryengine, entity script, entity, Properties, OnInit, OnReset, OnUpdate, OnTimer, SetTimer, GotoState, sample, door, entities.xml
about: A small CRYENGINE Lua entity: properties, start / reset, a timer and per-frame movement. Copy its structure.
status: valid Lua 5.1 and run with stand-in engine functions; every engine name checked in the public 5.x source. NOT run in the editor yet
---
- The global table's name = the file's name = the class name in `entities.xml`.
- `Properties` are what the level designer sees. Read them again in `OnReset`, which the editor calls when game mode starts and ends.
- Per-object values go on `self`, never in a file-level local: every entity of the class shares those.
- `OnUpdate(dt)` only runs while the entity is active: `self:Activate(1)`. Turn it off (`Activate(0)`) when nothing moves.
- `self:SetTimer(id, milliseconds)` calls `OnTimer(id, ms)` once. Set it again for the next time.

```lua
-- Lift.lua
Lift =
{
    Properties =
    {
        fHeight = 3,         -- metres it goes up
        fSpeed = 1.5,        -- metres per second
        fWait = 2,           -- seconds it waits at the top
        bEnabled = 1,
    },
}

local TIMER_WAIT = 1         -- a constant is fine at file level

function Lift:OnInit()
    self:OnReset()
end

function Lift:OnReset()
    self:KillTimer(TIMER_WAIT)
    if self.start then
        self:SetWorldPos(self.start)     -- back to where it began
    end
    local pos = self:GetWorldPos()
    self.start = { x = pos.x, y = pos.y, z = pos.z }
    self.offset = 0
    self.direction = 0
    self:Activate(0)
end

-- moved in the editor: that is its new start (or the next reset would put it back)
function Lift:OnTransformFromEditorDone()
    self.start = nil
    self:OnReset()
end

function Lift:GoUp()
    if self.Properties.bEnabled == 0 or self.direction ~= 0 then
        return
    end
    self.direction = 1
    self:Activate(1)
end

function Lift:OnUpdate(dt)
    local height = self.Properties.fHeight
    self.offset = self.offset + self.direction * self.Properties.fSpeed * dt
    if self.offset >= height then
        self.offset = height
        self.direction = 0
        self:Activate(0)
        self:SetTimer(TIMER_WAIT, self.Properties.fWait * 1000)
    elseif self.offset <= 0 then
        self.offset = 0
        self.direction = 0
        self:Activate(0)
    end
    self:SetWorldPos({ x = self.start.x, y = self.start.y, z = self.start.z + self.offset })
end

function Lift:OnTimer(timerId)
    if timerId == TIMER_WAIT then
        self.direction = -1
        self:Activate(1)
    end
end
```

Listed for the engine in the game's `entities.xml` (Assets root):

```xml
<!-- entities.xml -->
<Entities>
  <Entity Name="Lift" Script="Scripts/Entities/Lift.lua"/>
</Entities>
```
