# 6.4 Abilities and weapons: Weapon Attachment
tags: abilities, and, weapons, node-reference, svfire, manual, cryengine
about: C++: CWeaponAttachmentComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Weapon Attachment
**C++:** CWeaponAttachmentComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CWeaponAttachmentComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Weapon Attached** ['m', 'Out: Attached'] | True while this weapon is bound to a character joint. |
|  |  |
| **Set Weapon Attachment Offset** ['m', 'In: Position Offset, Rotation Offset Degrees'] | Position and rotation (degrees) of the weapon on its joint; applied straight away. |
|  |  |
| **Is Weapon Attached** ['m', 'Out: Attached'] | True while this weapon is bound to a character joint. The same function as the Is Weapon Attached above, under a second node. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Weapon Owner** ['m', 'Out: Owner Entity'] | The entity the weapon is attached to. |
|  |  |
| **Get Weapon Attachment Status** ['m', 'Out: Status'] | Reports why the last attachment attempt succeeded or failed. |
|  |  |
| **Set Weapon Aim Enabled** ['m', 'In: Enabled'] | Turns the per-frame aim pitch solve on or off at runtime. |
|  |  |
| **Set Aim Debug** ['m', 'In: Enabled'] | Draws the camera ray in green, the real barrel ray in red, and an angular error readout. |
|  |  |
| **Set Aim Offset** ['m', 'In: Pitch Degrees, Yaw Degrees'] | Sets the tuning correction in degrees applied after the aim solve. |
|  |  |
| **Nudge Aim Offset** ['m', 'In: Pitch Degrees, Yaw Degrees'] | Adds to the tuning correction; bind to keys and walk it in fractions of a degree while watching the error readout. |
|  |  |
| **Get Aim Offset** ['m', 'Out: Offset'] | Current tuning correction as X = pitch degrees, Y = yaw degrees; read it back to bake into the component properties. |
|  |  |
| **Set Aim Muzzle Offset** ['m', 'In: Muzzle Offset'] | Local barrel origin used by the aim solve; should match Basic Weapon's Muzzle Offset. |
|  |  |
| **Get Aim Error Degrees** ['m', 'Out: Error Degrees'] | Angle between the barrel and the line to the aim point; drive this into a HUD bar to tune without the debug draw. |
|  |  |
| **Calibrate Aim To Target** ['m', 'In: Target Entity'] ['m', 'Out: Success'] | Aim at a small target entity and fire this once; it solves the offset that puts the barrel through the target origin, applies it, and logs the numbers. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Weapon Attached** ['m', 'Pins: Owner Entity Id, Joint Name'] | Sent when an independent weapon entity is bound to a character joint. |
| **Weapon Detached** ['m', 'Pins: Previous Owner Entity Id'] | Sent after the weapon is released from its character attachment. |
