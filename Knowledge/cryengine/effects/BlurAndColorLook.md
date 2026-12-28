# Blur, grey and contrast for the whole screen
tags: post effect, blur, saturation, grayscale, contrast, screen effect, hurt effect, setposteffectparam, menu blur
about: Change the picture with post effects and put the old values back.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
gEnv->p3DEngine->GetPostEffectParam("Global_User_Saturation", m_previousSaturation);     // remember first
gEnv->p3DEngine->SetPostEffectParam("Global_User_Saturation", 0.2f);                      // almost grey

gEnv->p3DEngine->SetPostEffectParam("FilterBlurring_Type", 0.0f);
gEnv->p3DEngine->SetPostEffectParam("FilterBlurring_Amount", 1.0f);                       // blurred

gEnv->p3DEngine->SetPostEffectParam("FilterBlurring_Amount", 0.0f);                       // back
gEnv->p3DEngine->SetPostEffectParam("Global_User_Saturation", m_previousSaturation);
```

- These are global and stay on after your component is gone. Restore on close, on Reset and in OnShutDown.
- Read the old value once when you switch the effect **on**. Read it again while it is on and you "restore" the effect itself.
- Two components that both change the saturation: the second remembers the first one's value. Let one component own the look.
- More of this kind: Global_User_Contrast, Global_User_ColorC, _ColorM, _ColorY.
