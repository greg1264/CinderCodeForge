# 1.14 Character Select: What a swap does
tags: character, select, svfire, manual, cryengine
about: • A weapon in hand is hidden, let go of, and put back on the same joint of the new body about a third of a second later.
status: reference (svfire manual v48)
---
### What a swap does
• A weapon in hand is hidden, let go of, and put back on the same joint of the new body about a third of a
second later. Its graph gets no Weapon Detached or Weapon Attached. • The Animation Queue carries on with the same movement on the new body. An action cut off by the swap sends Action Finished with Reached End false, so attack gates still open. • A Character File that does not load leaves the old body on, with a warning, rather than an invisible player. • Esc puts the Animated Mesh's own File back, and each Animation Set its own folder, so nothing from play is saved into the level. • With From / To empty, the swap does not touch the folders, so folders set by the graph stay. A slot with From / To always wins, at the end of the swap.
