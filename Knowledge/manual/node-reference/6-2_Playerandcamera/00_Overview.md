# 6.2 Player and camera
tags: player, and, camera, node-reference, svfire, manual, cryengine
about: Mouse look, the camera, movement keys, the screen raycast, character choice and skill points.
status: reference (svfire manual v48)
---
# 6.2 Player and camera
Mouse look, the camera, movement keys, the screen raycast, character choice and skill points.

> **Quick start**
> 1. These components sit on mplayer. Their nodes are under each component's name in Add Node.
> 2. In C++: include the header named under the component, such as GameTokenSchematyc/GameTokenSchematyc.h for Player Mouse Yaw.
> 3. On the player: m_pEntity->GetComponent<CPlayerMouseYawComponent>(). From another entity, find the player with Nodes::Players::GetLocalPlayer() first.
> 4. Call the function shown under the node.


> **Tip**
> Sensitivity and Invert changed by a Set node go back to the Properties values when game mode ends, so trying out an options menu in Sandbox never changes the level.


> **Common Mistake**
> Raycast From Screen with Text 2 empty only casts. Fill Text 2 with the action, such as use, to send the raycast signal to doors and every other listener.


### It works if…

**It works if…**
- The node shows under the component's name once the component is on mplayer.
- GetComponent on the player gives a pointer, not nullptr.

*Every setting and node is on the next pages: "6.2 Player and camera: in detail".*
