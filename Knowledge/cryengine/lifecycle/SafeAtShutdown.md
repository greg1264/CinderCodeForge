# Lists and pointers that survive shutdown
tags: shutdown, destructor, onshutdown, static, crash on exit, level unload, registry, listener list
about: Why static lists of components are never freed, and what a destructor may touch.
status: from the user's own working code (Components/DestroyableMesh.cpp, Components/AISpawnZone.cpp, Components/AimZoom.cpp)
---
Components are destroyed after the DLL's static objects are gone. A `static std::vector` that a destructor still uses is a crash on exit. Keep such a list on the heap and never free it:

```cpp
std::vector<SHidden>& Hidden()
{
	static std::vector<SHidden>* s_pHidden = new std::vector<SHidden>();
	return *s_pHidden;
}
```

In a destructor and in OnShutDown():
- Take yourself out of lists and input listeners. Nothing else.
- Don't use other components of the entity: they may already be gone. Give the camera, HUD or console values back in the Reset event, where everything still exists.
- Don't remove entities you spawned: on level unload they are being torn down as well. Just forget the ids.

```cpp
void CEntitySpawnerComponent::OnShutDown()
{
	m_spawned.clear();   // level teardown removes the spawned entities itself
	m_pending.clear();
}
```
