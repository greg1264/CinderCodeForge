# 1.14 Character Select: Picking it on the New Game menu
tags: character, select, svfire, manual, cryengine
about: The stats page of the New Game menu has a button per character.
status: reference (svfire manual v48)
---
### Picking it on the New Game menu
The stats page of the New Game menu has a button per character. Its signal reaches mplayer, and **Characters::Apply Player Character** takes the signal's Text as Name. Apply Player Character works from any graph; with Entity empty it finds the Local Player (chapter 1.1).
The name has to match a slot's Name, apart from letter case. When it does not, the console says so, naming the player as he is called now: **[Character Select] 'hh' has no character named 'enemy'**. hh is mplayer, renamed by the New Game menu.
