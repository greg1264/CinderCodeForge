# 3.20 Character Select from code: A swap, frame by frame
tags: character, select, from, code, logic-in-code, svfire, manual, cryengine
about: A swap, frame by frame: When, Apply, The next frames, The swap, 0.3 s later, Next Update
status: reference (svfire manual v48)
---
### A swap, frame by frame

| When | What happens |
| --- | --- |
| Apply | Save Token is written. Every weapon whose Weapon Attachment names this entity as its owner is hidden and gets ReleaseForCharacterSwap: unbound with no Weapon Detached, and its own Auto Attach held off for 3 seconds. No weapon in hand: the swap is now. |
| The next frames | Character Select waits until the engine has really unbound them from the old body: none of each weapon's SchematycWeapon_<id> attachments still holds an object, at most 1 second. A body removed with an unbind still queued trips AttachmentManager.cpp line 2667. |
| The swap | Animated Mesh: SetCharacterFile, SetDefaultAnimationName, LoadFromDisk, ResetObject, the calls editing File in the Properties panel makes. Then the slot's Material, or none. Then the From / To folders (none when both are empty), then AnimationQueue::CharacterChanged. The mesh keeps its entity slot, so everything that finds the character finds the new one. |
| 0.3 s later | AttachAfterCharacterSwap on the same joint, with no Weapon Attached. Retried every 0.25 seconds, up to 8 times. The weapons are shown again. |
| Next Update | Character Changed goes to the graph. |
