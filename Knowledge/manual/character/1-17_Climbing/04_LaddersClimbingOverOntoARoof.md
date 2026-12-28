# 1.17 Climbing: Ladders, Climbing over onto a roof
tags: climbing, character, svfire, manual, cryengine
about: The feet run from Hang Offset Z at the top down to Height below the origin.
status: reference (svfire manual v48)
---
### Ladders
The feet run from Hang Offset Z at the top down to Height below the origin. With the origin at the top, Height is the length of the ladder. The origin may sit at the ladder's foot instead, as in figure 1.39: then Hang Offset Z and Climb Over Offset Z measure up from the ground, and Height should be 0, or the player can climb down into the ground.
A ladder is never grabbed by itself, so walking past one does not catch you. Try Grab takes it, and the player slides onto it in Attach Time.

### Climbing over onto a roof
Pulling up lands the feet on the real surface under the Climb Over spot: it looks from 1 m above to 1.5 m below it. When the authored spot was off, the console says **Climb: climb over spot moved ... m**. Raise or lower Climb Over Offset Z, or the Climb Point, until the line stops.
