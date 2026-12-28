# 3.25 Climbing from code: What happens underneath
tags: climbing, from, code, logic-in-code, svfire, manual, cryengine
about: What happens underneath: Part, Finding, Auto grab, Physics, Input, Pull up, Signals
status: reference (svfire manual v48)
---
### What happens underneath

| Part | What it does |
| --- | --- |
| Finding | Each enabled, visible Climb Point is checked: the feet within Width plus Grab Distance along the edge, within Grab Distance of the hang spot (on a ladder, the nearest point on it), and the body within Grab Angle of facing it. The nearest wins. Within Grab Distance of the climb over spot, from on top, climbs down: Try Grab only. |
| Auto grab | Every frame while not climbing: ledges only, in the air, or on the ground with Auto Grab On Ground. A ledge let go of is skipped from the ground until it is out of reach. |
| Physics | Keep Collider: pe_player_dynamics bActive 0, and a zero pe_action_move each frame so nothing drifts; the capsule moves with SetPos. Off: EnablePhysics(false). Both are put back at the end, with the body stood upright. |
| Input | Block Action Map through SimpleUIMenu::HoldInputOff, the same hold menus and the Input nodes use; skipped when someone else already holds it. Keys come from an IInputEventListener that never eats them. Mouse yaw stops through Player Mouse Yaw's SetZoomSensitivityScale(0). |
| Pull up | Up first for 60% of Climb Over Time, then forward; climbing down is the reverse. A ray from 1 m above to 1.5 m below the spot (terrain, static and rigid, skipping the player) finds the floor; the feet end 0.05 m above it. |
| Signals | Queued, then sent on the next update: to the graph, then to ClimbSignals listeners. |
| Game mode | Entering or leaving ends any climb with no signal, and clears keys and timers. Leaving puts every Set back. |
| Files | Components/Climb.h/.cpp, built on its own (NoUberFile). Uses SimpleUIMenu.h for the input hold and GameTokenSchematyc.h for Player Mouse Yaw. |
