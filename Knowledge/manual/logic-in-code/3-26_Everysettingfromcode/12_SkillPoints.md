# 3.26 Every setting from code: Skill Points
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: Skills, Start Points and Load Saved At Start are read when a game starts; Max Per Skill on the next Spend Point; Save To Tokens and Token Prefix on the next cha
status: reference (svfire manual v48)
---
### Skill Points
Skills, Start Points and Load Saved At Start are read when a game starts; Max Per Skill on the next Spend Point; Save To Tokens and Token Prefix on the next change. **CSkillPointsComponent** in **Components/SkillPoints.h**.

| Setting | Set | Get |
| --- | --- | --- |
| Skills | `SetSkills(text)` | `GetSkills()` |
| Start Points | `SetStartPoints(int)` | `GetStartPoints()` |
| Max Per Skill | `SetMaxPerSkill(int)` | `GetMaxPerSkill()` |
| Save To Tokens | `SetSaveToTokens(bool)` | `GetSaveToTokens()` |
| Load Saved At Start | `SetLoadSavedAtStart(bool)` | `GetLoadSavedAtStart()` |
| Token Prefix | `SetTokenPrefix(text)` | `GetTokenPrefix()` |
