# Index: manual/character/1-21_AIthatcommitsUtilityandRetreat
- manual/character/1-21_AIthatcommitsUtilityandRetreat/00_Overview - Stops AI flipping between actions, and lets an AI pick Attack, Chase, Retreat or Hold by score: distance, health, ammo and allies.
- manual/character/1-21_AIthatcommitsUtilityandRetreat/01_AIThatCommitsUtilityAndRetreatInDetail - Two parts. The first part works on every AI with no new component: an action is kept for a short time and movement waits for a ...
- manual/character/1-21_AIthatcommitsUtilityandRetreat/02_Part1NoMoreFlicker - Never delayed by Min Action Time: leaving Idle or Patrol, Chase to Attack, going to Hurt or Dead, and any graph Set Basic AI Ac...
- manual/character/1-21_AIthatcommitsUtilityandRetreat/03_Part2BasicAIUtility - Every Think Interval, while the Brain has a target, it scores each choice from 0 to 1 and the highest wins.
- manual/character/1-21_AIthatcommitsUtilityandRetreat/04_Settings - Settings: Property, Enabled, Property, Think Interval, Aggression, Ally Courage, Ally Radius
- manual/character/1-21_AIthatcommitsUtilityandRetreat/05_Nodes - Every Set goes back to the Properties value when game mode ends.
