# 1.1 The player entity: The player entity: in detail, Stock components
tags: the, player, entity, character, svfire, manual, cryengine
about: Everything the player does hangs off one entity, mplayer.
status: reference (svfire manual v48)
---
## 1.1 The player entity: in detail
Everything the player does hangs off one entity, **mplayer**. It carries a handful of stock CRYENGINE components, the custom ones from Game.dll, and a few components added and renamed in Schematyc. Its graphs then wire those together.

### Stock components

| Component | What it is for |
| --- | --- |
| Animated Mesh | The character model and physics. **Animation Queue** animates it (chapter 1.6). |
| Camera | The view. Local Camera Pitch rotates this, not the body. |
| Character Controller | Walking physics. **Set Velocity** is how the movement functions move the player. |
| Input | Registers the keys and sends **On Action Pressed** / **On Action Released**. |
| SensorVolume | Volume the entity can be detected with. |
