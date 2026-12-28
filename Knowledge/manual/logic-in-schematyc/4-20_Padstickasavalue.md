# 4.20 Pad stick as a value
tags: pad, stick, value, logic-in-schematyc, svfire, manual, cryengine
about: Walk with the left stick as an axis: one action, its Value tested three ways, into the Move Direction Queue.
status: reference (svfire manual v48)
---

# 4.20 Pad stick as a value
Walk with the left stick as an axis: one action, its Value tested three ways, into the Move Direction Queue.

> **Quick start**
> 1. ConstructionGraph: **RegisterXboxAction**, Name walk, Input Id **Left Thumb Y Axis**, only Receive Hold Events ticked.
> 2. Graph: **Input::On Action Changed** into a Switch [String] with a walk case.
> 3. Value into **Greater Than** 0.25, **Less Than** -0.25 and the rest, each into a Branch.
> 4. Above: Press Direction walkforward, Release Direction walkbackward. Below: the other way round.
> 5. In between: Release Direction both. The queue and the animation graph do the rest.


> **Tip**
> Test against 0.25 and -0.25, not 0. A stick rarely stops at exactly 0, so an Equal 0 test can leave the player walking.


> **Common Mistake**
> Binding a key to the axis name. A key sends Value 1 for press and hold whichever key it is, so S would walk forward. Keep keys on walkforward and walkbackward (chapter 1.18).


### It works if…

**It works if…**
- Pushing the stick forward walks, pulling it back walks back.
- Letting go of the stick stops the player.
- W still walks, and the two do not fight.

*Every setting and node is on the next pages: "4.20 Pad stick as a value: in detail".*

## 4.20 Pad stick as a value: in detail
Chapter 1.18 binds stick directions as buttons, which needs no new graph. This is the other way: the stick as a value. It is worth it when how far the stick is pushed should matter, or to test the value in a graph.
Register: Left Thumb Y Axis, Hold On Action Changed Switch [String] Greater Than

| Value | Wire it to |
| --- | --- |
| Greater Than 0.25 | Move Direction Queue::Press Direction walkforward, then Release Direction walkbackward. |
| Less Than -0.25 | Press Direction walkbackward, then Release Direction walkforward. |
| Neither | Release Direction walkforward and walkbackward. |

On Action Changed keeps firing while the stick moves. That is safe: pressing a held direction again only moves it to the front of the queue, and Direction Changed is sent only when the direction in charge changes (chapter 1.4).
The same again for strafing: a second action, say strafe, on **Left Thumb X Axis**, with strafeleft below -0.25 and straferight above 0.25.
Figure 1.43 in chapter 1.18 shows a test graph built this way with Equal, Greater Than and Less Than against 0, plus ToString and Log to print each value. Watch the console while moving the stick to pick your own thresholds.

