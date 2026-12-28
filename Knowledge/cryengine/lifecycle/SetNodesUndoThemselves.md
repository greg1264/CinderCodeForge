# Set nodes that undo themselves after play
tags: set node, tuningrestore, remember, restore, properties, saved into level, authored value, string setting, vec3 setting
about: A value changed by a node during play must go back when game mode ends, or it gets saved into the level.
status: from the user's own working code (Components/TuningRestore.h, Components/Door.cpp)
---
Plain values (float, int32, bool, enum) go through CTuningRestore (Components/TuningRestore.h). Text and Vec3 keep a copy of their own, because CTuningRestore only takes plain values (it doesn't compile for text).

```cpp
void SetUseRange(float v) { m_tuning.Remember(m_useRange); m_useRange = v; }   // plain value

void CDoorComponent::SetKeys(const Schematyc::CSharedString& keys)             // string
{
	if (!m_keysChanged)
	{
		m_authoredKeys = m_keys;   // the Properties value, the first time only
		m_keysChanged = true;
	}
	m_keys = keys;
}

void CDoorComponent::End()
{
	m_tuning.Restore();
	if (m_keysChanged) { m_keys = m_authoredKeys; m_keysChanged = false; }
}
```

- Remember comes **before** the change.
- An action (Open Door, Go To Floor) is not a setting: it doesn't go through this.
- Calling Remember outside game mode is wrong: there a Set is a real edit. Guard with gEnv->IsGameOrSimulation() when a node can run in the editor.
