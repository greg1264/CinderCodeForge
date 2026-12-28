# A node with several outputs
tags: output pins, several outputs, bindoutput, reference parameter, return value, function node, schematyc function, bindinput index
about: Return value and reference parameters as output pins, with the right index numbers.
status: names checked against the CRYENGINE 5.7 headers (EnvFunction.h); written for this note, not run in a game
---
```cpp
bool FindTarget(float range, Schematyc::ExplicitEntityId& target, float& distance);

auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CTurretComponent::FindTarget, "{NEW-GUID}"_cry_guid, "Find Target");
pFunction->SetDescription("Nearest enemy within Range");
pFunction->BindOutput(0, 'foun', "Found", "False when nobody is near");
pFunction->BindInput(1, 'rang', "Range", "Metres", 20.0f);
pFunction->BindOutput(2, 'targ', "Target");
pFunction->BindOutput(3, 'dist', "Distance");
componentScope.Register(pFunction);
```

- Index 0 is the return value. The parameters count from 1. With a void function there is no 0.
- A parameter by value or by const reference is an input, a plain reference is an output.
- Every parameter needs its Bind line. A forgotten one gives a node that doesn't work.
- Set all outputs on every way out of the function, or the graph gets the values of the call before.
- Output 'foun' is a label, not a type: cryengine/schematyc/PinIds.
