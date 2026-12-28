# 3.10 Drawing on the screen
tags: drawing, the, screen, logic-in-code, svfire, manual, cryengine
about: How the HUD, crosshair and menus draw.
status: reference (svfire manual v48)
---

# 3.10 Drawing on the screen
How the HUD, crosshair and menus draw.

> **Quick start**
> 1. Every box is one **Draw2dImage** call.
> 2. A plain box uses the white texture, tinted.
> 3. A sprite uses the atlas texture and its rectangle. A nine-slice is nine boxes.
> 4. Text goes through the font, not this call.


> **Tip**
> Load an atlas once and keep its id. That is what makes drawing cheap.


> **Common Mistake**
> The plugin must release loaded atlases in its destructor, or they leak on every DLL reload.


### It works if…

**It works if…**
- Sprites draw, and bars fall back to plain boxes with no atlas.

*Every setting and node is on the next pages: "3.10 Drawing on the screen: in detail".*

## 3.10 Drawing on the screen: in detail
The HUD, the crosshair and the menus are all drawn the same way: a 2D image call per rectangle, made through the auxiliary renderer while the frame is being built.

```cpp
IRenderAuxImage::Draw2dImage(x, y, w, h, textureId,
                             u0, v0, u1, v1, angle, r, g, b, a);
```
• A solid rectangle is that call with the renderer's white texture, tinted. That is what a bar with no atlas falls
back to. • A sprite is the same call with the atlas texture and the sprite's rectangle as its UVs. A nine-slice is nine of them. • The renderer flips the vertical coordinate. In this project that flip is handled in exactly one place in UISprite, so nothing above it has to think about it. • Text goes through the font interface rather than this call, which is why font size is in pixels and scales with the screen height.
An atlas is loaded once with **EF_LoadTexture** and held by id. Holding it is what makes the draw cheap, and it is also why the plugin destructor has to release it: the reference belongs to the module, not to the entity that asked for it.

