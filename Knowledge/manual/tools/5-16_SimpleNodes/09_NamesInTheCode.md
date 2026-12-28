# 5.16 Simple Nodes: Names in the Code
tags: simple, nodes, tools, svfire, manual, cryengine
about: The Any template's whole Code, for a String Any: // Any In: pass that In's Text on (the most recent one wins).
status: reference (svfire manual v48)
---
## 5.16 Simple Nodes: Code and files

### Names in the Code

| Write | Means |
| --- | --- |
| **{Reset} (an Exec input)** | True when that In fired. |
| **{Value} (a data input)** | Its value. A repeated one: {Value %d}(number). |
| **{Result} = ... (a data output)** | Sets the output. A repeated one: {Result %d}(number, value). |
| **Fire({Out}), Fire({Out %d}, n)** | Fires an Exec output. |
| **{Count}, {Total}** | A setting's value; a remembered value (read or set). |
| **{fired number}, {entity}** | Which copy of a repeated In fired (1, 2 ...); the entity running the graph. |
| **return** | Stops early. Remembered values and outputs are kept either way. |

The Any template's whole Code, for a String Any:
`// Any In: pass that In's Text on (the most recent one wins).` `{Result} = {Text %d}({fired number});` `{Which} = {fired number};` `Fire({Out});`
