# 6.2 Player and camera: Skill Points
tags: player, and, camera, node-reference, svfire, manual, cryengine
about: C++: CSkillPointsComponent, in Components/SkillPoints.h.
status: reference (svfire manual v48)
---
### Skill Points
**C++:** CSkillPointsComponent, in Components/SkillPoints.h. Get it with GetComponent<CSkillPointsComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Add Points** ['m', 'In: Amount'] | Adds points available to spend, e.g. when an item is collected. Amount 0 does nothing. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Spend Point** ['m', 'In: Skill'] ['m', 'Out: Spent'] | Puts one available point into a skill. Sends Skill Raised, or Skill Point Refused. |
|  |  |
| **Set Available Points** ['m', 'In: Amount'] | Sets the points available to spend (loading a save, testing). |
|  |  |
| **Set Skill Total** ['m', 'In: Skill, Total'] | Sets how many points are in a skill (loading a save, testing). Doesn't send Skill Raised. |
|  |  |
| **Refund All Points** ['m', 'No pins'] | Every skill back to 0; its points become available again. |
|  |  |
| **Get Available Points** ['m', 'Out: Available'] | Points available to spend. |
|  |  |
| **Get Skill Total** ['m', 'In: Skill'] ['m', 'Out: Total'] | Points in a skill; 0 for a name not in Skills. |
|  |  |
| **Get Points Earned** ['m', 'Out: Earned'] | Points earned altogether, spent or not. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Skill Raised** ['m', 'Pins: Skill, Total, Available'] | A point went into a skill. Use it to raise max health, mana and so on. |
| **Skill Point Refused** ['m', 'Pins: Skill, Reason'] | Spend Point did nothing: no points available, the skill isn't in Skills, or it is at Max Per Skill. |
| **Skill Points Changed** ['m', 'Pins: Available, Earned'] | Points were added, spent, set or refunded. Refresh menu labels or the HUD here. |
