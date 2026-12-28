# 6.1 Global nodes: Weapon Attachments
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::WeaponAttachments, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Weapon Attachments
**C++:** Nodes::WeaponAttachments, in Components/GlobalNodes.h. Defined at the end of GameTokenSchematyc/GameTokenSchematyc.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Attach Entity To Character Joint** ['m', 'In: Owner Entity, Attachment Entity, Joint'] ['m', 'Name, Local Rotation Degrees'] ['m', 'Out: Attached'] | Global command that attaches one entity to an owner character joint with a joint-local rotation. |
|  |  |
| **Detach Entity From Character Joint** ['m', 'In: Attachment Entity'] ['m', 'Out: Detached'] | Global command that releases the supplied attachment entity from its current character joint. |
|  |  |
