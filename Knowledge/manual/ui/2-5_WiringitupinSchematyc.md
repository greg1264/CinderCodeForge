# 2.5 Wiring it up in Schematyc
tags: wiring, schematyc, ui, svfire, manual, cryengine
about: The nodes that feed the HUD.
status: reference (svfire manual v48)
---

# 2.5 Wiring it up in Schematyc
The nodes that feed the HUD.

> **Quick start**
> 1. From **Start**: **Apply HUD Layout**, once.
> 2. Health: **Get [health]** into **Set HUD Bar Value**, Index 1.
> 3. Stamina: **Get [Stamina]** into Set HUD Bar Value, Index 2.
> 4. Ammo: the clip and ammo pool signal into Set HUD Bar Value, Index 3.


> **Tip**
> No need to call Apply HUD Layout again after changes: the file is re-checked by itself.


> **Common Mistake**
> A typed number in a node's properties is ignored when that input has a wire. The wire wins.


### It works if…

**It works if…**
- Health, stamina and ammo all move in game.

*Every setting and node is on the next pages: "2.5 Wiring it up in Schematyc: in detail".*

## 2.5 Wiring it up in Schematyc: in detail

### Load the layout once
Run **Apply HUD Layout** once, from Start. You don't need to call it again after changes: the file is re-checked automatically.

### Health (slot 1)

### Stamina (slot 2)

### Ammo (slot 3)
Wired inputs override the numbers typed in a node's properties. Typed values are only used for inputs with no wire, like Index.

