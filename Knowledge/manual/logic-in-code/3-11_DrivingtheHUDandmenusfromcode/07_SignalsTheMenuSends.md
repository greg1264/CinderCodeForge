# 3.11 Driving the HUD and menus from code: Signals the menu sends
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: Each signal is a struct in SimpleUIMenu.h, reflected the same way as chapter 3.6:
status: reference (svfire manual v48)
---
### Signals the menu sends
Each signal is a struct in **SimpleUIMenu.h**, reflected the same way as chapter 3.6:

```cpp
struct SUIMenuButtonClickedSignal
{
    static void ReflectType(Schematyc::CTypeDesc<SUIMenuButtonClickedSignal>& desc)
    {
        desc.SetGUID("{60B27A2E-...}"_cry_guid);
        desc.SetLabel("Menu Button Clicked");
        desc.AddMember(&SUIMenuButtonClickedSignal::buttonName, 'name',
                       "ButtonName", "Button Name",
                       "Name given to the button in the layout file", CSharedString());
        // Page and Text follow
    }
```

```cpp
    Schematyc::CSharedString buttonName, page, text;
};
```
