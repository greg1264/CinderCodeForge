# 1.5 Looking around and the crosshair
tags: looking, around, and, the, crosshair, character, svfire, manual, cryengine
about: Turn with the mouse, look up and down, and put a crosshair in the middle.
status: reference (svfire manual v48)
---

# 1.5 Looking around and the crosshair
Turn with the mouse, look up and down, and put a crosshair in the middle.

> **Quick start**
> 1. Add **Player Mouse Yaw**. Tick **Automatic Input** and **Drive Camera Pitch**.
> 2. Add **Local Camera Pitch**. Set **Minimum / Maximum Pitch** (default -80 and 80).
> 3. In Start, call **Show Crosshair**.
> 4. In **Configure Crosshair**, give Centre X and Y a negative number: that means the live viewport centre.


> **Tip**
> The body only turns; only the camera looks up and down. So the character always stands upright.


> **Common Mistake**
> **Hide HUD** does not hide the crosshair. Use **Hide Crosshair**.


### It works if…

**It works if…**
- Mouse left and right turns the body.
- Mouse up and down stops at the pitch limits.
- The crosshair stays centred when the window changes size.

*Every setting and node is on the next pages: "1.5 Looking around and the crosshair: in detail".*

## 1.5 Looking around and the crosshair: in detail
Turning and looking are split between two components on purpose. **Player Mouse Yaw** rotates the body around Z; **Local Camera Pitch** pitches only the Camera component, between its Minimum Pitch and Maximum Pitch. The body never tips, so the character keeps standing upright while the view looks up or down.

### The crosshair
The crosshair belongs to Simple HUD but is separate from the rest of it: **Show Crosshair** and **Hide Crosshair** are not affected by Show HUD or Hide HUD. **Configure Crosshair** takes a centre, arm length, centre gap, stroke thickness and a centre dot; a negative Centre X or Y means "use the live viewport centre", which is the same place **Get Viewport Center X / Y** returns.

| Local Camera Pitch property | Meaning |
| --- | --- |
| Sensitivity | Degrees added per unit of mouse Y. |
| Invert Y | Reverses the vertical direction. |
| Start Pitch | Where the view starts looking, in degrees. |
| Minimum / Maximum Pitch | How far down and up the view can go. The defaults are -80 and 80. |


