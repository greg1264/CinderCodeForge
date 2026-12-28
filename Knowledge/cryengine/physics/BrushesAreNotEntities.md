# The ray hit something, but the entity is null
tags: brush, vegetation, null entity, foreign data, render node, getforeigndata, static, tree, what did i hit, getentityfromphysics, returns null
about: Brushes and plants are render nodes: how to find out which model was hit.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
Walls, rocks and trees placed as brushes or painted as vegetation are no entities. GetEntityFromPhysics gives null for them, and that is correct.

```cpp
IEntity* pEntity = gEnv->pEntitySystem->GetEntityFromPhysics(hit.pCollider);
if (pEntity == nullptr && hit.pCollider->GetiForeignData() == PHYS_FOREIGN_ID_STATIC)
{
	IRenderNode* pNode = static_cast<IRenderNode*>(hit.pCollider->GetForeignData(PHYS_FOREIGN_ID_STATIC));
	if (pNode != nullptr)
	{
		const EERType type = pNode->GetRenderNodeType();           // eERType_Brush, eERType_Vegetation ...
		if (IStatObj* pModel = pNode->GetEntityStatObj())
			CryLog("hit model %s", pModel->GetFilePath());
	}
}
```

- Check the foreign data type before the cast. Terrain and entities carry something else there.
- Don't keep the IRenderNode pointer. Painted vegetation is rebuilt by the engine while you walk.
- An id of INVALID_ENTITYID in the hit signal is fine. Send "World Hit" with it so the graph can tell.
