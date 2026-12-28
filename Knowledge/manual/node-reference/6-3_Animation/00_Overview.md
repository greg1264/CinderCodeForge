# 6.3 Animation
tags: animation, node-reference, svfire, manual, cryengine
about: Movement and one-shot animations, Animation Sets, and knowing when an animation ends.
status: reference (svfire manual v48)
---
# 6.3 Animation
Movement and one-shot animations, Animation Sets, and knowing when an animation ends.

> **Quick start**
> 1. Animation Queue and the Animation Sets go on the character. Add Animation End Watcher or Watched Animation Player when a graph must know an animation finished.
> 2. In C++: #include "Components/AnimationQueue.h" or "Components/AnimationSet.h".
> 3. Animation File pins take Schematyc::AnyLowLevelAnimationName: set its value to the .caf path (chapter 3.14).
> 4. To move every set to another character's folder at once: Nodes::Animations::SetCharacterFolder (chapter 3.20).


> **Tip**
> Play Base Animation, and Play From Set for any slot that is not One Shot, do nothing when that animation is already playing, so they are safe to call every frame.


> **Common Mistake**
> GetComponent<CAnimationSetComponent>() gives only the first set, and a character has one per weapon. Use CAnimationSetComponent::GetSetsOnEntity (chapter 3.14).


### It works if…

**It works if…**
- The animation plays from code as it does from the node.
- Action Finished still reaches the graph when code queued the action.

*Every setting and node is on the next pages: "6.3 Animation: in detail".*
