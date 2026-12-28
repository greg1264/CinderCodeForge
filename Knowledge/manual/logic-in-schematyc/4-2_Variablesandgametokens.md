# 4.2 Variables and game tokens
tags: variables, and, game, tokens, logic-in-schematyc, svfire, manual, cryengine
about: Pick a variable or a game token, and save tokens between runs.
status: reference (svfire manual v48)
---

# 4.2 Variables and game tokens
Pick a variable or a game token, and save tokens between runs.

> **Quick start**
> 1. Only this entity cares, or it changes every frame: a **variable**.
> 2. Several entities need it, like health or gold: a **game token**.
> 3. Read with **Get Int / Float / String**, write with **Set**.
> 4. Save: **Save Persistent Tokens** with a name. Load: **Load Persistent Tokens**.
> 5. Test, then read, change and write. Not all in one step.


> **Tip**
> **Persistent Save Exists** tells a new character (false) from a returning one (true).


> **Common Mistake**
> A token that always reads 0 is usually a misspelled name. Get says nothing when a token does not exist.


### It works if…

**It works if…**
- The value is the same in every graph that reads the token.
- A saved character loads back with its values.

*Every setting and node is on the next pages: "4.2 Variables and game tokens: in detail".*

## 4.2 Variables and game tokens: in detail
A variable belongs to one entity. A **game token** is global: any entity, in any graph, can read and write the same token by name. That difference decides which to use more often than anything else does.

| Use a variable when | Use a game token when |
| --- | --- |
| Only this entity cares, for example iswalkforward. | Several entities need the same number, for example health or gold. |
| It changes every frame. | It is read and written occasionally. |
| It is scratch state inside one graph. | It has to survive this entity being replaced. |


### The token nodes

| Node | What it does |
| --- | --- |
| Get Int / Get Float / Get String | Reads a token by name. |
| Set Int / Set Float / Set String | Writes it. The token must already exist in the level's token library. |
| Check Int | Compares a token to a value and reports equal or not, without wiring up a Get and a compare node. |

The shape of that graph is the one to copy for anything token-backed: test first, then read, change and write. Reading and writing in one step looks tidier and is how two senders end up overwriting each other's work in the same frame.

### Tokens that survive: saves and new characters
Two corrections to the table above. The Set nodes create a token that does not exist yet. The Get nodes read 0, or an empty string, from a token that does not exist, and say nothing. A value that is always 0 usually means a misspelled name, or a token never set in this run.

| Node | What it does |
| --- | --- |
| Exists | Whether a token exists right now. |
| Save Persistent Tokens | Writes every token to a named file under %USER%/GameTokenSaves. Success says whether it worked. |
| Load Persistent Tokens | Reads one back. Loaded Count is -1 on error. |
| Persistent Save Exists | True if a save with that name exists. Loads nothing. False means a new character, or the first run. |
| Store All Level Tokens / Restore Level Tokens | Carry every token across a level load or change. |
| Delete Persistent Token Save | Removes one save. Delete All Persistent Token Saves removes them all. |

A value that varies, such as maxhealth, lives in a variable while the game runs. The token is only its saved copy: at Level Started, load the token into the variable if it Exists, and write the variable back to the token before saving.
A graph that Sets a token every frame, a debug UI for example, overwrites whatever was just loaded. Set a token when the value changes.

