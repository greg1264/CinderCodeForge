# 3.26 Every setting from code: Debug Log
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: All picked up on the next frame.
status: reference (svfire manual v48)
---
### Debug Log
All picked up on the next frame. Set Position and Set Text Size now go back at Esc as well. **CDebugLogComponent** in **Components/UIDebugLog.h**.

```cpp
pLog->SetVisibleLines(20);
pLog->SetLineLifetime(5.0f);
pLog->SetColor(ColorF(0.4f, 1.0f, 0.4f, 1.0f));   // R, G, B and A at once
```

| Setting | Set | Get |
| --- | --- | --- |
| Position X, Position Y | `SetPositionX(float)` `SetPositionY(float)` `SetPosition(x, y)` | `GetPositionX()` `GetPositionY()` |
| Text Size | `SetTextSize(float)` | `GetTextSize()` |
| Line Spacing | `SetLineSpacing(float)` | `GetLineSpacing()` |
| Visible Lines | `SetVisibleLines(int)` | `GetVisibleLines()` |
| Max Lines | `SetMaxLines(int)` | `GetMaxLines()` |
| Scroll Speed | `SetScrollSpeed(float)` | `GetScrollSpeed()` |
| Line Lifetime | `SetLineLifetime(float)` | `GetLineLifetime()` |
| Collapse Repeats | `SetCollapseRepeats(bool)` | `GetCollapseRepeats()` |
| Fade Old Lines | `SetFadeOldLines(bool)` | `GetFadeOldLines()` |
| Show Background | `SetShowBackground(bool)` | `GetShowBackground()` |
| Draw In Editor | `SetDrawInEditor(bool)` | `GetDrawInEditor()` |
| Color R, G, B, A | `SetColorR(float) ...` `SetColor(ColorF)` | `GetColorR() ...` `GetColor()` |
