# Is this entity me, or a part of me?
tags: parent, getparent, child, getchild, part, belongs to, held weapon, wheel, handle, same thing
about: Walk up the parents, so a door handle counts as the door and a held gun as its holder.
status: from the user's own working code (Components/Door.cpp, Components/InPlayerSight.cpp)
---
```cpp
bool CDoorComponent::IsPartOfThisDoor(EntityId entityId) const
{
	for (const IEntity* pEntity = gEnv->pEntitySystem->GetEntity(entityId); pEntity != nullptr; pEntity = pEntity->GetParent())
	{
		if (pEntity == m_pEntity) return true;
	}
	return false;
}
```

Children: `for (int i = 0; i < pEntity->GetChildCount(); ++i) pEntity->GetChild(i)`.

Use it whenever an entity comes from a ray, a trigger or a signal: the part that was touched is often not the entity that has the component. The other way round, a trigger has to leave its own children out.
