# 3.4 Properties in the Sandbox panel
tags: properties, the, sandbox, panel, logic-in-code, svfire, manual, cryengine
about: Add a setting to a component's Properties panel.
status: reference (svfire manual v48)
---

# 3.4 Properties in the Sandbox panel
Add a setting to a component's Properties panel.

> **Quick start**
> 1. One **AddMember** per setting, in ReflectType.
> 2. Give it the member, a four-letter id, a name, a label, a tooltip and a default.
> 3. Pick the type: bool is a tick box, float a number, a string a text box, an enum a dropdown.


> **Tip**
> Rename the label any time. It is only what you see.


> **Common Mistake**
> Changing the four-letter id or the name resets that setting to its default in every saved level.


### It works if…

**It works if…**
- The setting shows in the panel with its tooltip.
- Its value is still there after saving and reloading the level.

*Every setting and node is on the next pages: "3.4 Properties in the Sandbox panel: in detail".*

## 3.4 Properties in the Sandbox panel: in detail
Every line in a component's properties panel is one **AddMember**. The arguments are the member, a four-character id, the name used in the file, the label shown in the panel, the tooltip, and the default:

```cpp
desc.AddMember(&CScreenRaycastComponent::m_ignoreSelf, 'igsf',
               "IgnoreSelf",             // saved in the level file
               "Ignore This Entity",     // shown in the panel
               "Always skip the entity this component is on",
               true);                    // default
```
The four-character id and the name are what a saved level looks the value up by. Renaming the label is safe at any time; changing the id or the name silently resets that property back to its default in every level and prefab already saved.

### What a property can be

| Type | How it appears |
| --- | --- |
| bool | A tick box. |
| int32 / float | A number box, with arrows. |
| Schematyc::CSharedString | A text box, used here for entity names and action maps. |
| An enum with its own ReflectType | A dropdown. The ability **Type** and the menu's **Color Look** are enums. |
| ColorF / Vec3 | A colour swatch or three boxes. |
| A resource type | A text box with a file picker, for a texture, an animation or a particle effect. |
| A struct with its own ReflectType | A collapsible group. Player Abilities uses one per ability, which is what gives the four **Ability 1** to **Ability 4** sections. |

Reading a property at run time is just reading the member. Writing one from a node is allowed, but it is a live change only: nothing in the level file changes, and the value goes back to what the panel says the next time the level loads.

