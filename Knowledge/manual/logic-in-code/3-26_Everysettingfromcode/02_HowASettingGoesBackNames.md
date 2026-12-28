# 3.26 Every setting from code: How a setting goes back, Names
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: How a setting goes back, Names: Kind of value, Number, bool, enum, Text, file name, Vec3, Character Select slot, Rule, Enabled gets the component's name, Numbered slots take the number, 1 to 8
status: reference (svfire manual v48)
---
### How a setting goes back

| Kind of value | How |
| --- | --- |
| Number, bool, enum | CTuningRestore: the first Set remembers the Properties value (chapter 3.16). |
| Text, file name, Vec3 | The component keeps its own copy and a changed flag, put back on the same Reset. |
| Character Select slot | A copy of the whole slot, one per slot number. |


### Names

| Rule | Example |
| --- | --- |
| Set / Get + the Properties name without spaces | Zoom Speed: SetZoomSpeed, GetZoomSpeed |
| A name an action node already uses gets a longer one | Door Locked: SetStartLocked. SetDoorLocked still locks the door now. |
| Enabled gets the component's name | SetZoneEnabled, SetStartEnabled |
| Numbered slots take the number, 1 to 8 | SetSlotTypes(1, "container"), SetCharacterSlot(2, slot) |
| Values out of range are held in it | A negative range or time becomes 0 |
| In the tables, text means Schematyc::CSharedString | Pass "use" or a CSharedString |
