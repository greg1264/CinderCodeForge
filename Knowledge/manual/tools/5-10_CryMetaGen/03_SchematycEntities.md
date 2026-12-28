# 5.10 CryMetaGen: Schematyc entities
tags: crymetagen, tools, svfire, manual, cryengine
about: Version 0.2.2 also writes metadata for Schematyc entity files (.schematyc_ent), so an entity class copied in from elsewhere shows in the Asset Browser.
status: reference (svfire manual v48)
---
### Schematyc entities
Version 0.2.2 also writes metadata for Schematyc entity files (.schematyc_ent), so an entity class copied in from elsewhere shows in the Asset Browser. Overwrite existing metadata works for them too, keeping each asset's ID. Supported types are now particles and Schematyc entities.

| Field | Written as |
| --- | --- |
| source | Empty, as Sandbox writes it for a Schematyc entity. |
| timestamp | The .schematyc_ent file's modified time. |
| Details | None. |

A type that still cannot be written shows **Can't overwrite: type not supported yet** when Overwrite existing metadata is ticked, rather than a tick box that does nothing.
Two .schematyc_ent files with the same GUID confuse Sandbox, and renaming one is not enough. Move the old copy out of the Assets folder.
