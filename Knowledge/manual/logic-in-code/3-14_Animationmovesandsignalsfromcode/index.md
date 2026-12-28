# Index: manual/logic-in-code/3-14_Animationmovesandsignalsfromcode
- manual/logic-in-code/3-14_Animationmovesandsignalsfromcode/00_Overview - Drive animation and the move queue from your own component.
- manual/logic-in-code/3-14_Animationmovesandsignalsfromcode/01_AnimationMovesAndSignalsFromCodeInDetail - The components added for the character in Section 1 are ordinary C++ classes, and the functions behind their nodes are public.
- manual/logic-in-code/3-14_Animationmovesandsignalsfromcode/02_FindingThem - The components sit on the same entity, added in the editor like any other.
- manual/logic-in-code/3-14_Animationmovesandsignalsfromcode/03_Movement - The key handling from chapter 3.9 feeds the Move Direction Queue with the same names the graph uses, and the Update plays whate...
- manual/logic-in-code/3-14_Animationmovesandsignalsfromcode/04_WeaponsRunningAndAttacksAClipWithoutASet - The node outputs are the return values.
- manual/logic-in-code/3-14_Animationmovesandsignalsfromcode/05_ReadingTheAnimationSetsWhatCodeCannotDoYet - An entity usually has several sets, and GetComponent only hands back the first, the same problem the gates have in chapter 3.7.
- manual/logic-in-code/3-14_Animationmovesandsignalsfromcode/06_SignalsByNameFromCode - The send function lives in the NamedSignalsDetail namespace in NamedSignals.cpp, with no header, as chapter 3.7 describes.
