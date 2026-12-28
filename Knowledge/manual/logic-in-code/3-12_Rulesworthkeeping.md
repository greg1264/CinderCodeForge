# 3.12 Rules worth keeping
tags: rules, worth, keeping, logic-in-code, svfire, manual, cryengine
about: The habits that stop quiet bugs.
status: reference (svfire manual v48)
---

# 3.12 Rules worth keeping
The habits that stop quiet bugs.

> **Quick start**
> 1. Don't change a GUID or a four-letter id once something uses it. If a GUID has to change, right-click the project's .cryproject file and run Generate/repair metadata.
> 2. Warn once, not every frame.
> 3. Check every pointer before an engine call.
> 4. Multiply by frame time.
> 5. Queue, don't call back into a graph from inside one.


> **Tip**
> Labels and descriptions can change any time. Improve them freely.


> **Common Mistake**
> Sandbox acting strange after a rebuild? Restart it before debugging. A reloaded DLL can look exactly like a code bug.


### It works if…

**It works if…**
- Saved levels keep their settings after a rebuild.

*Every setting and node is on the next pages: "3.12 Rules worth keeping: in detail".*

## 3.12 Rules worth keeping: in detail
Most of what goes wrong in a game DLL goes wrong quietly, in a level that loads without complaining and has lost a setting. These are the habits that avoid it.

| Rule | Why |
| --- | --- |
| A GUID is best never changed once something uses it. | Components, nodes and signals are all stored by GUID. Change one and every level or graph using it silently loses that piece. If one has to change, right-click the project's .cryproject file and run Generate/repair metadata. |
| A four-character id never changes either. | Properties and pins are saved by id. A rename resets the value to its default or drops the wire. |
| Labels and descriptions can change freely. | They are display only. Improving them costs nothing. |
| Warn once, not every frame. | A graph asking for a misspelled name runs at frame rate. The console nodes keep a set of names already warned about; the HUD does the same with missing sprites. |
| Check the pointer before every engine call. | gEnv, pRenderer, pConsole and the Schematyc object can all be null, especially while a level is loading or Sandbox is reloading the DLL. |
| Release what the module holds. | Textures and listeners outlive the entity that made them. The plugin destructor is the only place that is certain to run on a DLL reload. |
| Multiply by frame time. | Anything per-frame that skips it runs at a different speed on a different machine. |
| Queue rather than re-enter. | Calling back into a graph from inside a node it is running is how a single frame turns into an infinite loop. Deliver on the next update, or cap the chain and warn. |

When a rebuilt Game.dll makes Sandbox behave oddly rather than crash, restart it before debugging. A reloaded module with a stale texture or a listener still attached from the previous load looks exactly like a code bug.

