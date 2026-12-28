# 6.1 Global nodes: Game Tokens
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::GameTokens, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Game Tokens
**C++:** Nodes::GameTokens, in Components/GlobalNodes.h. Defined at the end of GameTokenSchematyc/GameTokenSchematyc.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Float** ['m', 'In: Token Name, Value'] | Creates or sets a float GameToken. |
|  |  |
| **Set Int** ['m', 'In: Token Name, Value'] | Creates or sets an integer GameToken. |
|  |  |
| **Set Bool** ['m', 'In: Token Name, Value'] | Creates or sets a boolean GameToken. |
|  |  |
| **Set String** ['m', 'In: Token Name, Value'] | Creates or sets a string GameToken. |
|  |  |
| **Set Vector3** ['m', 'In: Token Name, Value'] | Creates or sets an X/Y/Z coordinate GameToken. |
|  |  |
| **Set Transform** ['m', 'In: Token Name, Transform'] | Stores a Schematyc Transform as position, rotation, and scale GameTokens. |
|  |  |
| **Get Float** ['m', 'In: Token Name'] ['m', 'Out: Value'] | Reads a GameToken as float. |
|  |  |
| **Get Int** ['m', 'In: Token Name'] ['m', 'Out: Value'] | Reads a GameToken as integer. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Bool** ['m', 'In: Token Name'] ['m', 'Out: Value'] | Reads a GameToken as boolean. |
|  |  |
| **Get String** ['m', 'In: Token Name'] ['m', 'Out: Value'] | Reads a GameToken as string. |
|  |  |
| **Get Vector3** ['m', 'In: Token Name'] ['m', 'Out: Value'] | Reads a GameToken as X/Y/Z coordinates. |
|  |  |
| **Get Transform** ['m', 'In: Token Name'] ['m', 'Out: Transform'] | Reconstructs a Schematyc Transform from position, rotation, and scale GameTokens. |
|  |  |
| **Exists** ['m', 'In: Token Name'] ['m', 'Out: Exists'] | Checks whether a GameToken exists. |
|  |  |
| **Delete** ['m', 'In: Token Name'] | Deletes a runtime GameToken. |
|  |  |
| **Add Float** ['m', 'In: Token Name, Amount'] | Adds an amount to a float GameToken. |
|  |  |
| **Add Int** ['m', 'In: Token Name, Amount'] | Adds an amount to an integer GameToken. |
|  |  |
| **Add Vector3** ['m', 'In: Token Name, Amount'] | Adds an X/Y/Z offset to a Vector3 GameToken. |
|  |  |
| **Check Float** ['m', 'In: Token Name, Value'] ['m', 'Out: Equal'] | Compares a GameToken with a float. |
|  |  |
| **Check Int** ['m', 'In: Token Name, Value'] ['m', 'Out: Equal'] | Compares a GameToken with an integer. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Check Bool** ['m', 'In: Token Name, Value'] ['m', 'Out: Equal'] | Compares a GameToken with a boolean. |
|  |  |
| **Check String** ['m', 'In: Token Name, Value'] ['m', 'Out: Equal'] | Case-insensitive GameToken string comparison. |
|  |  |
| **Check Vector3** ['m', 'In: Token Name, Value'] ['m', 'Out: Equal'] | Compares a Vector3 GameToken with X/Y/Z coordinates. |
|  |  |
| **Get Token Count** ['m', 'Out: Count'] | Returns the number of real GameTokens currently loaded. |
|  |  |
| **Store All Level Tokens** ['m', 'No pins'] | Stores all tokens so they can be restored after a level reload or change. |
|  |  |
| **Restore Level Tokens** ['m', 'No pins'] | Restores tokens previously stored for a level reload or change. |
|  |  |
| **Increment Reload Count** ['m', 'In: Token Name'] ['m', 'Out: Count'] | Increments an integer token and returns the new reload count. |
|  |  |
| **Save Persistent Tokens** ['m', 'In: Save Name'] ['m', 'Out: Success'] | Saves all tokens to a named XML file under the CRYENGINE user folder. |
|  |  |
| **Load Persistent Tokens** ['m', 'In: Save Name'] ['m', 'Out: Loaded Count'] | Loads a named token XML file; returns token count, or -1 on error. |
|  |  |
| **Persistent Save Exists** ['m', 'In: Save Name'] ['m', 'Out: Exists'] | True if a Save Persistent Tokens file with this name exists; loads nothing. False means a new character / first run. |
|  |  |
