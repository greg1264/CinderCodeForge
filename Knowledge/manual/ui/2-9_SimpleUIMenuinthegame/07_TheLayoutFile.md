# 2.9 Simple UI Menu in the game: The layout file
tags: simple, menu, the, game, ui, svfire, manual, cryengine
about: The Menu Editor writes this for you.
status: reference (svfire manual v48)
---
### The layout file
The Menu Editor writes this for you. It is plain XML, so small edits by hand are fine, and the menu picks up a saved change within half a second while it is open, keeping the current page.

```cpp
<Menu refWidth="1920" refHeight="1080" startPage="main" backdropA="120">
  <Page name="main">
    <Panel  name="frame"  anchor="Center" width="560" height="500"/>
    <Label  name="title"  anchor="Center" offsetY="-180" fontSize="44" text="MENU"/>
    <Button name="resume" anchor="Center" offsetY="-80" width="360" height="64"
            text="Resume" fontSize="28" action="close"/>
  </Page>
</Menu>
```
