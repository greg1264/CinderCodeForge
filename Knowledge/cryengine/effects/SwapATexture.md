# Put another texture into a material at run time
tags: texture, settexture, eftt_diffuse, video, screen, picture, addref, itexture, emittance, crash
about: IMaterial::SetTexture only swaps an entry that exists, and it doesn't count the new texture.
status: from the user's own working code (Components/ScreenKiosk.cpp)
---
Do it on your own copy of the material (cryengine/effects/OwnMaterialCopy).

```cpp
IRenderShaderResources* pResources = pTarget != nullptr ? pTarget->GetShaderItem().m_pShaderResources : nullptr;
if (pResources == nullptr || pResources->GetTexture(EFTT_DIFFUSE) == nullptr) return;   // no Diffuse entry: SetTexture would crash

ITexture* pTexture = gEnv->pRenderer->EF_GetTextureByID(textureId);
if (pTexture == nullptr) return;
pTexture->AddRef();                              // once per swap: the material releases it when it is deleted
pTarget->SetTexture(textureId, EFTT_DIFFUSE);
```

- Only when the id changes, never every frame: each swap needs its own AddRef.
- EF_LoadTexture counts, EF_GetTextureByID doesn't.
- To make it glow (Illum shader): the same with EFTT_EMITTANCE. The material needs a texture there and an Emissive Intensity above 0.
- Tell the user in the warning what to do: "give it a Diffuse texture in the Material Editor (any picture)".
