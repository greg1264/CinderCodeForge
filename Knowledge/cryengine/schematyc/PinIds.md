# Schematyc pin IDs are not types
tags: schematyc, bindinput, bindoutput, addmember, pin, pin id, pin type, type id, four letters, char4, int32, float, node input, schematyc_make_env_function
about: The 4 letters in BindInput / BindOutput / AddMember are only an ID. The type comes from the C++ parameter or member.
status: lesson (elevator component run 2026-12-24: about 40 look-ups for a type code that doesn't exist; the int32 version then built)
---
**The letters in single quotes are the pin's own name for the engine, nothing else.** Any 1 to 4 letters work. Each pin of the same node needs
different ones, and they stay the same later (saved graphs know the pin by them).

**The pin's type is the type of the C++ parameter.** There is no list of type codes: don't search for one.

```cpp
void SetCount(int32 count);        // int32 parameter = int pin
void SetSpeed(float speed);        // float parameter = float pin

pFunction->BindInput(1, 'cnt', "Count");      // in the registration of SetCount
pFunction->BindInput(1, 'sped', "Speed");     // in the registration of SetSpeed
```

- 'valu', 'sped' and 'rad' are all float pins in real code: the letters say nothing about the type.
- The number before the letters is the parameter: 1 = the first one, 0 = the return value (BindOutput).
- AddMember works the same way: the letters are the property's ID, the type is the member's type.
- A whole number (a floor, a count, a slot) is an int32 pin. Don't make it a float and cast it.
