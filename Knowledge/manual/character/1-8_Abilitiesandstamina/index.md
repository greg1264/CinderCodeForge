# Index: manual/character/1-8_Abilitiesandstamina
- manual/character/1-8_Abilitiesandstamina/00_Overview - Abilities on keys, with mana and cooldowns, and a stamina bar.
- manual/character/1-8_Abilitiesandstamina/01_AbilitiesAndStaminaInDetail - Player Abilities holds four slots.
- manual/character/1-8_Abilitiesandstamina/02_Stamina - Stamina is a plain variable the graph raises and lowers, pushed into HUD slot 2 on the way out (chapter 2.4).
- manual/character/1-8_Abilitiesandstamina/03_ManaRegenCooldownPlayerAbilitiesOnItsOwnEntity - By default mana starts refilling the moment it is spent.
- manual/character/1-8_Abilitiesandstamina/04_WhereARaycastSpellFindsItsRay - The abilities entity has no Screen Raycast of its own.
- manual/character/1-8_Abilitiesandstamina/05_ReadingManaFromThePlayersGraphs - Component nodes only work on the entity the component is on, so mplayer's graphs can no longer use Player Abilities' own Get Mana.
- manual/character/1-8_Abilitiesandstamina/06_WhoHearsTheAbilitySignalsWhenItGoesWrong - Ability Used, Ability Ended and Not Enough Mana are sent to the entity the component is on: the abilities entity's own graph, n...
