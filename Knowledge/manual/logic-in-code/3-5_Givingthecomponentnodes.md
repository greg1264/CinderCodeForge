# 3.5 Giving the component nodes
tags: giving, the, component, nodes, logic-in-code, svfire, manual, cryengine
about: Turn a function into a node in Schematyc.
status: reference (svfire manual v48)
---

# 3.5 Giving the component nodes
Turn a function into a node in Schematyc.

> **Quick start**
> 1. **SCHEMATYC_MAKE_ENV_FUNCTION** with the function, a new GUID and a label.
> 2. **SetDescription**: the tooltip.
> 3. **BindOutput(0, ...)**: the return value. **BindInput(1, ...)**, 2, 3: the arguments.
> 4. **componentScope.Register**.


> **Tip**
> A node that works in any graph, with no component needed, goes in its own module instead, like the Console nodes.


> **Common Mistake**
> Inputs count from **1**, even when there is no output. And a node's GUID is best never changed once a graph uses it. If it has to, right-click the project's .cryproject file and run Generate/repair metadata.


### It works if…

**It works if…**
- The node shows under the component's name in Add Node.
- Every pin has a name.

*Every setting and node is on the next pages: "3.5 Giving the component nodes: in detail".*

## 3.5 Giving the component nodes: in detail
A node is a function on the component, registered inside the component's scope. The pattern is the same every time: make it, describe it, bind the inputs and outputs, register it.

```cpp
auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CSimpleHUDComponent::ApplyHUDLayout,
    "{9DE7A5C5-...}"_cry_guid, "Apply HUD Layout");
pFunction->SetDescription("Applies a CryHudGen layout file, then reloads it"
                          " automatically when the file is saved");
pFunction->BindOutput(0, 'ok__', "Success");
pFunction->BindInput (1, 'file', "Layout File");
componentScope.Register(pFunction);
```

| Part | What to know |
| --- | --- |
| The GUID | The node's identity, stored in every graph that uses it: best never changed. If it must, right-click the .cryproject file and run Generate/repair metadata. |
| The label | What the node is called in the Add Node menu, under the component's name. |
| BindOutput(0, ...) | Index 0 is the function's return value. A function returning bool gives the node a Boolean output pin. |
| BindInput(1, ...) | Arguments are numbered from 1, in the order the function takes them. A name not bound here shows as an unnamed pin. |
| The four-character id | Identifies the pin in saved graphs. Same rule as a property: renaming the label is safe, changing the id breaks the wire. |


### Nodes with no component
A node does not have to belong to a component. Registering it in its own module puts it in every graph in the project, whatever is on the entity. The console nodes are a plain example: a module GUID, a scope, and the same function pattern.

```cpp
registrar.RootScope().Register(SCHEMATYC_MAKE_ENV_MODULE(g_consoleModuleGuid, "Console"))
;
Schematyc::CEnvRegistrationScope scope = registrar.Scope(g_consoleModuleGuid);
```

```cpp
auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&GetConsoleNumber,
    "{85E0797D-...}"_cry_guid, "Get Console Number");
pFunction->BindOutput(0, 'valu', "Value");
pFunction->BindInput (1, 'name', "Name");
scope.Register(pFunction);
```
The trade-off is that a global node has no entity behind it. The engine calls it with no object, so it cannot know who asked; anything it needs has to arrive as an input. That single fact decides a lot of design, including how the signals by name in the next chapter had to be built.
The console nodes also show a smaller rule. Values are always written with **SetFromString**, the one setter that works on a variable of any type; **ICVar::Set(float)** asserts when the variable is not a float, which a graph writing a whole number would trip immediately.

