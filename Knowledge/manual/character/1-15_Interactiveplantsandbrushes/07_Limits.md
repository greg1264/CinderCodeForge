# 1.15 Interactive plants and brushes: Limits
tags: interactive, plants, and, brushes, character, svfire, manual, cryengine
about: • Removal lasts one play session.
status: reference (svfire manual v48)
---
### Limits
• Removal lasts one play session. Leaving game mode shows removed objects again, and saves do not keep
them yet. • The engine rebuilds painted-layer vegetation, such as CryLevelGen's, as the player moves. Removed plants are hidden again within half a second, and a ray that reaches one first passes through it. • A stand-in cannot move or animate the mesh. Doors, lids and levers stay real entities (chapter 1.13). • Small plants need the source-built engine (chapter 3.23). On a stock engine a plant without physics is never hit. • Every ray that asks for ray collision now stops on Pickable plants: weapon aim, shots and In Range's Line Of Sight too.
