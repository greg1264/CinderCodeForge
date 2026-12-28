# 3.11 Driving the HUD and menus from code
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: Do anything a graph does to the HUD or a menu, from C++.
status: reference (svfire manual v48)
---

# 3.11 Driving the HUD and menus from code
Do anything a graph does to the HUD or a menu, from C++.

> **Quick start**
> 1. Get the component: **GetComponent<CSimpleHUDComponent>()**, or the menu's.
> 2. Another entity? **FindEntityByName** first. Check both for null.
> 3. HUD: **SetHUDBarValue**, **ShowHUD**, **HideHUD**.
> 4. Menu: **ShowMenu**, **SetMenuLabelText**, **SetMenuSprite**...
> 5. Numbers into text first: format them, then set.


> **Tip**
> To react to a button with no graph, give it a **command:** action and handle the console command.


> **Common Mistake**
> Don't keep a component pointer across levels or game-mode toggles. Look it up again on **GameplayStarted**.


### It works if…

**It works if…**
- The bar or label changes from your code.

*Every setting and node is on the next pages: "3.11 Driving the HUD and menus from code: in detail".*

## 3.11 Driving the HUD and menus from code: in detail
Every node in Section 2 is a public method on **CSimpleHUDComponent** or **CSimpleUIMenuComponent**. Anything a graph can do to the HUD or a menu, another component can do directly, and usually with less ceremony.

### Getting hold of the component
On the same entity it is one call. The pattern from Player Abilities is worth copying whole, because it also warns once instead of every frame when the component is missing:

```cpp
CSimpleHUDComponent* pHUD = m_pEntity->GetComponent<CSimpleHUDComponent>();
if (pHUD == nullptr)
{
    if (!m_warnedNoHUD)
    {
        m_warnedNoHUD = true;
        CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING,
            "[My Thing] '%s' needs a Simple HUD component", m_pEntity->GetName());
    }
    return false;
}
```
From another entity, find the entity first. **GetComponent** returns null when it is not there, so both steps need checking:

```cpp
if (IEntity* pEntity = gEnv->pEntitySystem->FindEntityByName("mplayer"))
{
    if (CSimpleHUDComponent* pHUD = pEntity->GetComponent<CSimpleHUDComponent>())
        pHUD->SetHUDBarValue(1, health, maxHealth);
}
```
Cache the pointer for a frame if you like, but not across levels or a Sandbox game-mode toggle. The entity is rebuilt and the old pointer is stale; look it up again on **GameplayStarted**.

### The HUD in code
Slots, values and visibility work exactly as chapter 2.4 describes; these are the same six slots a graph writes to.

```cpp
bool ApplyHUDLayout(const CSharedString& file);       // load a CryHudGen layout
bool SetHUDBarValue(int32 index, int32 value, int32 maximum);
bool SetHUDBarText (int32 index, const CSharedString& text);
bool ShowHUD(int32 index);                           // 0 = the whole HUD
bool HideHUD(int32 index);
bool IsHUDVisible() const;
```
Two details are easy to trip over. **SetHUDBarValue** takes whole numbers on purpose: bars driven from ammo, lives or charges are counts, and an int32 keeps six decimal places from appearing when the same value is turned into text. And a bar has no value in the layout file at all, by design: the file owns how a bar looks, the code owns what it is worth, so the two can never disagree.

### Building a HUD with no layout file
SimpleUI is the comfortable way, but a bar can be set up entirely in code. This is how a tool or a debug overlay gets a readout without shipping an .xml:

```cpp
pHUD->ConfigureHUDBar(1, "Heat", 180.0f, 60.0f, 300.0f, 28.0f, 18.0f);
pHUD->SetHUDBarFillColor(1, 0.95f, 0.55f, 0.15f, 1.0f);
pHUD->SetHUDBarValue(1, 0, 100);
```
**ConfigureHUDBar** ignores a width or height at or below 1, so a value that arrives as zero quietly keeps the old size. **SetHUDBarSize** exists for when you want the size and nothing else.
The crosshair is separate from the rest of the HUD, and stays separate in code: **ShowCrosshair** and **HideCrosshair** are not affected by Show HUD or Hide HUD, and negative centre coordinates mean "use the live viewport centre".

```cpp
pHUD->ConfigureCrosshair(-1.0f, -1.0f, 10.0f, 4.0f, 2.0f, true);
pHUD->SetCrosshairColor(1.0f, 1.0f, 1.0f, 0.85f);
pHUD->ShowCrosshair();
```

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

### Label text, button text and fields
The four text setters look interchangeable and are not. Each writes into its own override list, and the lists are consulted separately when the layout is re-read:

| Call | What it writes into |
| --- | --- |
| SetMenuLabelText | Labels only, in the label list. |
| SetMenuButtonText | Buttons and fields, in the shared text list. |
| SetMenuFieldText | The same shared text list, which is why filling a field and setting a button's caption are the same mechanism. |
| SetMenuSprite | Panels and buttons, in the sprite list. Labels are skipped: a label has no box. |
| Keeping labels apart from buttons is deliberate. A slot panel called **health**, a button called **health** and a label called **health** can coexist, and writing to one does not disturb the others. Within a kind, though, the name is shared across every page, so four labels called **count** all change together. |  |
| The override lists are also what makes a change survive the layout file being saved in the Menu Editor. Setting a label re-reads the layout and then re-applies every override on top, so a live readout is not wiped by an edit while the game runs. **GetMenuFieldText** reads the live text straight from the element, so it reflects whatever the player has typed: |  |
|  |  |
| Numbers have to be made into text first. There is no overload taking an int; format it, then set it. That is the C++ version of the ToString node in chapter 2.9. |  |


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

### Sent on the next update, never on the spot
The menu does not call ProcessSignal from where the click happens. A click arrives in an input callback, part way through the engine's input handling, and running a graph from there means a graph can close the menu, or delete the entity, underneath the code still walking its elements. So each signal is pushed onto a list and delivered from the component's Update:

```cpp
void CSimpleUIMenuComponent::FlushSignals()
{
    // Swapped out first: a graph reacting to one of these may queue more.
    std::vector<SPendingSignal> signals;
    signals.swap(m_pendingSignals);
```

```cpp
    Schematyc::IObject* pObject = m_pEntity->GetSchematycObject();
    if (pObject == nullptr)
        return;
```

```cpp
    for (const SPendingSignal& pending : signals)
    {
        // ... ProcessSignal(the matching struct, GetGUID());
    }
}
```
• The swap before the loop is the whole trick. A graph answering Menu Button Clicked by opening another
page queues a Page Changed signal while the loop runs, and appending to a vector being iterated is how that turns into a crash. • It is the same reasoning as the signals by name in chapter 3.6, and as the queue in the plane and vehicle components: never re-enter a graph from inside the thing it is running. • It also means the signal arrives one frame after the click. Nothing in a graph notices, but code timing against it should not expect the same frame.
A component of your own can send these too, once it holds a menu pointer: they are ordinary structs. Prefer the menu's own methods first, though, because they also keep the override lists in step.

### Reacting to a button without a graph
The menu sends **Menu Button Clicked** as a Schematyc signal, so a component cannot simply subscribe to it. Two ways round that, both used in this project:
• Give the button action **none** and let a small graph forward the click to a node on your own component. The
graph stays two nodes wide and the work stays in C++. • Give the button **command:** and act on the console command instead. This is what the options pages do, and it needs no graph at all.

### How the two components already talk to each other
**Hide HUD While Open** is worth studying, because the obvious version of it would be wrong. The menu does not find the HUD components and switch them off; it raises a count, and the HUD asks about that count before it draws:

```cpp
// SimpleUIMenu.h
namespace SimpleUIMenu
{
    bool IsHUDSuppressed();   // true while any open menu hides the HUD
    bool IsBlockingInput();   // true while any open menu has the maps off
}
```

```cpp
// in the HUD's draw
if (SimpleUIMenu::IsHUDSuppressed())
    return;
```
Because it is a count rather than a flag, two menus open at once behave correctly, and because the HUD changes none of its own state, it comes back exactly as it was, with the same slots hidden as before. The Vehicle Driver reads **IsBlockingInput** for the same reason, so it never switches an action map back on underneath an open menu.
That is the general shape for one component affecting another: publish a small free function that answers a question, and let the other side ask. Reaching across and writing another component's state is what makes state impossible to restore afterwards.

