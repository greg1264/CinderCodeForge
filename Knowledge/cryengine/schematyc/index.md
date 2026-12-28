# Index: cryengine/schematyc
- cryengine/schematyc/AnglesAsProperties - Use CAngle, or a float with "degrees" in its label.
- cryengine/schematyc/FilePickers - Use the engine's resource types so Sandbox shows a browse button.
- cryengine/schematyc/FunctionWithSeveralOutputs - Return value and reference parameters as output pins, with the right index numbers.
- cryengine/schematyc/GuidRules - Every SCHEMATYC_MAKE_ENV_FUNCTION and every component type must have its own fresh GUID. Sharing a GUID is a hard error.
- cryengine/schematyc/NumbersWithLimits - Give a number a slider with limits, and clamp it in code anyway.
- cryengine/schematyc/PinIds - The 4 letters in BindInput / BindOutput / AddMember are only an ID. The type comes from the C++ parameter or member.
- cryengine/schematyc/RenameWithoutLosingValues - What identifies a property in saved levels and what may be changed freely.
- cryengine/schematyc/SignalsVsFunctions - Functions are inbound (Schematyc calls your code). Signals are outbound (your code notifies the graph).
- cryengine/schematyc/StructsAsProperties - A foldout group in the property grid, made from a small struct.
