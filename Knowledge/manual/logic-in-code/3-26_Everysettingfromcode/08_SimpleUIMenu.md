# 3.26 Every setting from code: Simple UI Menu
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: Layout and atlas swap on the next frame, Toggle Key and Keyboard Navigation on the next key, the rest when the menu next opens.
status: reference (svfire manual v48)
---
### Simple UI Menu
Layout and atlas swap on the next frame, Toggle Key and Keyboard Navigation on the next key, the rest when the menu next opens. **CSimpleUIMenuComponent** in **Components/SimpleUIMenu.h**.

```cpp
pMenu->SetLayoutFile("Textures/UI/pause.menu.xml");
pMenu->SetBlurBackground(true);
pMenu->SetBlurAmount(0.8f);           // held to 0..1
pMenu->ShowMenu();
```

| Setting | Set | Get |
| --- | --- | --- |
| Layout File | `SetLayoutFile(text)` | `GetLayoutFile()` |
| Atlas File | `SetAtlasFile(text)` | `GetAtlasFile()` |
| Toggle Key | `SetToggleKey(text)` | `GetToggleKey()` |
| Open On Start | `SetOpenOnStart(bool)` | `GetOpenOnStart()` |
| Keyboard Navigation | `SetKeyboardNavigation(bool)` | `GetKeyboardNavigation()` |
| Show Cursor | `SetShowCursor(bool)` | `GetShowCursor()` |
| Block Player Input | `SetBlockPlayerInput(bool)` | `GetBlockPlayerInput()` |
| Input Action Map | `SetInputActionMap(text)` | `GetInputActionMap()` |
| Second Input Action Map | `SetSecondInputActionMap(` `text)` | `GetSecondInputActionMap()` |
| Hide HUD While Open | `SetHideHUDWhileOpen(bool)` | `GetHideHUDWhileOpen()` |
| Blur Background | `SetBlurBackground(bool)` | `GetBlurBackground()` |
| Blur Amount | `SetBlurAmount(float)` | `GetBlurAmount()` |
| Color Look | `SetColorLook(bool)` | `GetColorLook()` |
| Look Brightness | `SetLookBrightness(float)` | `GetLookBrightness()` |
| Look Contrast | `SetLookContrast(float)` | `GetLookContrast()` |
| Look Saturation | `SetLookSaturation(float)` | `GetLookSaturation()` |
