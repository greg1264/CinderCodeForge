# Warn once, not on every frame
tags: crywarning, crylog, log, spam, flood, once, warning, crylogalways, validator
about: A message in Update fills the log sixty times a second.
status: from the user's own working code (Components/InRange.cpp, Components/AnimationQueue.cpp)
---
```cpp
if (!m_warnedMissing)
{
	m_warnedMissing = true;
	CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "[In Range] '%s': no entity named '%s'", m_pEntity->GetName(), m_targetName.c_str());
}
```

- Clear the flag when the setting changes, when it works again and when play starts.
- Different names or files: remember the last one that failed (`stricmp(m_lastMissingFile.c_str(), szFile) != 0`), or a std::set of names.
- Say **which** component, **which** entity and **what to do**: "no mesh on this entity (add a Static Mesh component)".
- CryWarning = something is wrong. CryLog = information. CryLogAlways = shown at every log level: only behind a Debug Logging property.
- `string` in "%s" needs .c_str().
