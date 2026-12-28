# Index: manual/logic-in-code/3-20_CharacterSelectfromcode
- manual/logic-in-code/3-20_CharacterSelectfromcode/00_Overview - Pick the player's character, and move the Animation Sets' folders, from C++.
- manual/logic-in-code/3-20_CharacterSelectfromcode/01_CharacterSelectFromCodeInDetail - Character Select (chapter 1.14) is a C++ class like the rest, and the functions behind its nodes are public.
- manual/logic-in-code/3-20_CharacterSelectfromcode/02_PickingACharacter - StepCharacter(1) and StepCharacter(-1) move to the next or previous filled slot.
- manual/logic-in-code/3-20_CharacterSelectfromcode/03_MovingTheFolders - There are three ways, the same as in the graph (chapter 1.14).
- manual/logic-in-code/3-20_CharacterSelectfromcode/04_ASwapFrameByFrame - A swap, frame by frame: When, Apply, The next frames, The swap, 0.3 s later, Next Update
- manual/logic-in-code/3-20_CharacterSelectfromcode/05_RulesItKeeps - • Nothing goes into the graph from inside a node: Character Changed is sent from the next Update (chapter 3.12).
