# 3.11 Driving the HUD and menus from code: The menu in code
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: Each returns false when nothing has that name, which is the Found output on the node.
status: reference (svfire manual v48)
---
### The menu in code

```cpp
bool ShowMenu();   bool HideMenu();   bool ToggleMenu();
bool IsMenuOpen() const;
bool GoToPage(const CSharedString& page);
```

```cpp
bool SetMenuButtonText   (const CSharedString& button, const CSharedString& text);
bool SetMenuLabelText    (const CSharedString& label,  const CSharedString& text);
bool SetMenuButtonEnabled(const CSharedString& button, bool enabled);
bool SetMenuSprite       (const CSharedString& element, const CSharedString& sprite);
```

```cpp
CSharedString GetMenuFieldText(const CSharedString& field) const;
bool          SetMenuFieldText(const CSharedString& field, const CSharedString& text);
```
Each returns false when nothing has that name, which is the **Found** output on the node. Names are shared across pages, so a call changes every element with that name in the whole menu.
An inventory panel filled from code rather than from a graph is then just a loop:

```cpp
for (int i = 0; i < 4; ++i)
{
    const string slot = string().Format("slot%d", i + 1);
    pMenu->SetMenuSprite(slot.c_str(), m_items[i].icon.c_str());
    pMenu->SetMenuLabelText((slot + "count").c_str(),
                            string().Format("%d", m_items[i].count).c_str());
}
```
A change made this way survives the layout file reloading, the same as one made from a node. What it does not survive is the level reloading: the layout file is the starting state, and anything set at run time has to be set again.
