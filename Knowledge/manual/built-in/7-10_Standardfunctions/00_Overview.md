# 7.10 Standard functions
tags: standard, functions, built-in, svfire, manual, cryengine
about: Schematyc's own math, text, Bool, number, vector, rotation, camera and Log functions.
status: reference (svfire manual v48)
---
# 7.10 Standard functions
Schematyc's own math, text, Bool, number, vector, rotation, camera and Log functions.

> **Quick start**
> 1. In Add Node, these are under the data type they work on: Bool, Int32, Float, String, Vector3 and so on, and Log.
> 2. Each is a function node: In and Out, inputs, and a Result.
> 3. Number types each have the same set: Add, Subtract, Multiply, Divide, Clamp, Random, comparisons and conversions.
> 4. Log writes to the console.
> 5. In C++ use the engine's own types instead: these functions are inside CrySchematyc and not in any header game code includes.


> **Tip**
> Divide and Modulus give 0 when B is 0, instead of crashing.


> **Common Mistake**
> Mixing number types. Int32 and Float are separate groups; convert with the type's To nodes first.


### It works if…

**It works if…**
- Result shows the value you expect in a Log node.
- Log text appears in the console.

*Every setting and node is on the next pages: "7.10 Standard functions: in detail".*
