# 1.17 Climbing
tags: climbing, character, svfire, manual, cryengine
about: Hang from ledges, pull up and climb ladders: by itself, from a graph, or from code.
status: reference (svfire manual v48)
---

# 1.17 Climbing
Hang from ledges, pull up and climb ladders: by itself, from a graph, or from code.

> **Quick start**
> 1. Give each ledge or ladder an entity of its own with a **Climb Point**. Put its origin on the top edge, with the red arrow (+Y) pointing into the wall.
> 2. Set **Climb Mode** to Ledge or Ladder, and **Width** to the full length of the edge. Tick **Debug Draw** while you set it up.
> 3. On the player (mplayer), add a **Climber** next to the Character Controller.
> 4. Ctrl+G. Jump at a ledge, or walk up to it facing it: the player grabs it by itself. **W** pulls up, **A/D** shimmy, **Space** lets go.
> 5. Ladders are never grabbed by themselves: call **Try Grab** from your use key (figure 1.41).


> **Tip**
> Nothing grabs at a high ledge? The feet must come within **Grab Distance** of the hang spot. A lip 2.7 m up is just out of the 0.8 default: raise it to 1.2.


> **Common Mistake**
> The red arrow pointing out of the wall. The player must face the way it points, within Grab Angle, so it never grabs. Turn the Climb Point round 180 degrees.


### It works if…

**It works if…**
- With Debug Draw on, the yellow edge sits on the lip and the red arrow points into the wall.
- The Climber's Debug Draw says **Hanging** when you jump at the ledge, and W puts you on top.
- On a ladder W and S climb, and S at the foot steps off.

*Every setting and node is on the next pages: "1.17 Climbing: in detail".*

## 1.17 Climbing: in detail
Two components do the climbing. Neither plays an animation: they move the player and send signals, and the player's graph plays the animations.

| Component | What it is for |
| --- | --- |
| Climb Point | On its own entity, one per ledge or ladder. Says where the edge is, which way is into the wall, and where the feet go. |
| Climber | On the player, next to the Character Controller. Finds Climb Points in reach, grabs them, moves the player along them, and hands control back when the climb ends. |


### Three ways to drive it
All three work at the same time, so use as many as you like.

| Way | What you do |
| --- | --- |
| By itself | Nothing to wire. **Auto Grab Ledges** grabs a ledge in reach while in the air, **Auto** **Grab On Ground** also while standing and facing it. **Keyboard Input** reads W, A, S, D and Space while climbing. |
| By graph | The Climber's nodes: Try Grab, Pull Up, Drop, Climb Move, Can Grab, and a Set and Get for every setting. Its signals tell the graph each step, for animations. |
| From C++ | Every node is a public function on the component, and every signal can be heard with **IClimbListener**. Chapter 3.25. |

When a graph or code sends a Climb Move that is not 0, it wins over the keys until it is set back to 0.

### Setting up a Climb Point
Make an entity for the ledge or ladder, add a Mesh if it needs something to see, and add **Climb Point** from the Game group. The entity's origin is the top edge: on the lip of a ledge, or where you climb off a ladder, centred along it.
Tick **Debug Draw** and look at it in the level. Tune Hang Offset until your hanging animation's hands sit on the yellow line.

| Colour | Shows |
| --- | --- |
| Yellow | The edge: Width long, centred on the origin. |
| Red arrow | Into the wall: the way the player faces while climbing. |
| Cyan | Where the feet are while hanging at the top: Hang Offset. |
| Green | Ladder only: its sides and its foot. |
| White | Where the feet land after climbing over: Climb Over Offset. |


| Property | What it does |
| --- | --- |
| Enabled | Can be grabbed. Turning it off while someone is on it makes them drop. Default on. |
| Climb Mode | Ledge: hang, shimmy and pull up. Ladder: climb up and down. Default Ledge. |
| Width | Metres along the edge, centred on the origin. Shimmying stops at its ends, so give it the whole length of the ledge. 0 is a single spot. Default 1. |
| Height | Ladder only: how far below the origin the feet can go. Default 3. |
| Hang Offset | Where the feet (the player's origin) are while hanging at the top, from the origin: -Y is out from the wall, -Z is down. Ladder: Y is how far back from the ladder, Z the highest the feet go. Default 0, -0.35, -1.9. |
| Climb Over Offset | Where the feet land after pulling up or climbing off the top. Default 0, 0.5, 0. |
| Allow Climb Over | Can pull up or climb off the top here. Off for a ledge with a wall above it. Default on. |
| Allow Climb Down | Try Grab while standing on top near the edge climbs down onto it. Default on. |
| Debug Draw | Draws the coloured lines, in the editor and in game mode. Default off. |


### Ladders
The feet run from Hang Offset Z at the top down to Height below the origin. With the origin at the top, Height is the length of the ladder. The origin may sit at the ladder's foot instead, as in figure 1.39: then Hang Offset Z and Climb Over Offset Z measure up from the ground, and Height should be 0, or the player can climb down into the ground.
A ladder is never grabbed by itself, so walking past one does not catch you. Try Grab takes it, and the player slides onto it in Attach Time.

### Climbing over onto a roof
Pulling up lands the feet on the real surface under the Climb Over spot: it looks from 1 m above to 1.5 m below it. When the authored spot was off, the console says **Climb: climb over spot moved ... m**. Raise or lower Climb Over Offset Z, or the Climb Point, until the line stops.

### The Climber
Add it to the player entity. Its defaults work for a Mixamo-sized character; most levels only need Grab Distance.

| Property | What it does |
| --- | --- |
| Enabled | Can grab. Turning it off while climbing makes it drop. Default on. |
| Auto Grab Ledges | Grabs a ledge in reach by itself while in the air. Never a ladder. Default on. |


| Property | What it does |
| --- | --- |
| Auto Grab On Ground | Also while standing, facing the ledge. A ledge you just let go of waits until you step out of reach. Default on. |
| Keyboard Input | W, A, S, D and Space work while climbing, with no wiring. Default on. |
| Block Action Map | This action map is off while climbing, so the normal move and jump keys stop. Camera pitch pauses with it. Empty leaves it alone. Default inputbindings. |
| Grab Distance | Metres from the feet to the hang spot, or the ladder, that still counts as in reach. Default 0.8. |
| Grab Angle | Degrees the body may face away from the wall and still grab. 180 grabs facing any way. Default 60. |
| Attach Time | Seconds to slide and turn onto the hang spot after grabbing. Default 0.2. |
| Shimmy Speed | Metres per second sideways along a ledge or ladder. Default 0.8. |
| Ladder Speed | Metres per second up and down a ladder. Default 1.2. |
| Climb Over Time | Seconds to pull up. Match your pull up animation. Default 1.2. |
| Climb Down Time | Seconds to climb down over the edge from on top. Default 1. |
| Up Climbs Over | Up pulls up from a ledge, and climbs off the top of a ladder. Default on. |
| Down Exits Ladder | Down at the foot of a ladder steps off. Default on. |
| Regrab Delay | Seconds after letting go before anything can be grabbed again. Default 0.4. |
| Freeze Mouse Yaw | The mouse cannot turn the body while climbing. Default on. |
| Keep Collider | Pauses the Character Controller but keeps its capsule, so raycasts still hit the player. Off switches physics fully off, like Vehicle Driver. Default on. |
| Debug Draw | The climb state on screen, and a line to the Climb Point in reach. Default off. |


### By itself: the keys
With Keyboard Input on, these work as soon as a climb starts. The keys are never eaten, so anything else listening still sees them.

| Key | On a ledge | On a ladder |
| --- | --- | --- |
| W | Pull up. After grabbing, let go of W and press it again. | Climb up. At the top, climb off. |
| S | Let go. | Climb down. At the foot, step off. |
| A, D | Shimmy left, right. | Shimmy, when Width allows. |
| Space | Let go. | Let go. |

Grabbing while W is held does not pull straight up: W has to be released first. That stops a jump with W held from going over the top in one move.

### By graph
Wire only what you need. The use key graph below grabs ladders, and is a good backup for ledges: Player Action Signal, a Switch [String] on Text 2 with a **use** case, into Climber::Try Grab.

| Node | What it does |
| --- | --- |
| Try Grab | Grabs the nearest ledge or ladder in reach. Standing on top near an edge, climbs down onto it instead. Grabbed is false when nothing is in reach. |
| Pull Up | Pulls up from a ledge, or climbs off the top of a ladder from anywhere on it. |
| Drop | Lets go and falls. |
| Climb Move | Right and Up, -1 to 1. Send the value on key press and 0 on release. Right shimmies, Up and Down climb a ladder. |
| Can Grab | Something is in reach right now, and which Climb Point: for a "climb" prompt. |
| Is Climbing, Get Climb State, Get Climb Point | What the Climber is doing now, and on what. |
| Set and Get nodes | A pair for every setting on both components. A Set lasts until game mode ends. |


| Signal | When, and what to do |
| --- | --- |
| Ledge Grabbed | Now hanging. Play the hang animation. |
| Ladder Entered | Now on a ladder. Play the ladder idle. |
| Pull Up Started | Climbing over has started; From Ladder says from where. Play the pull up. |
| Pull Up Done | Standing on top. Physics and normal movement are back. |
| Climb Down Started | Climbing down from on top; To Ladder says onto what. Ledge Grabbed or Ladder Entered follows. |


| Signal | When, and what to do |
| --- | --- |
| Ladder Exited | Stepped off the foot of a ladder. |
| Climb Dropped | Let go, or the Climb Point was turned off or removed. Falling. |
| Climb Move Changed | Started, stopped or changed direction: Moving, Right and Up. Pick the shimmy or climb animation here. |

Every signal but Climb Move Changed carries the Climb Point. With Block Action Map on inputbindings, the move keys stop by themselves. If your graph moves the player some other way, stop it on Ledge Grabbed, Ladder Entered and Climb Down Started, and start it again on Pull Up Done, Ladder Exited and Climb Dropped.

### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| Never grabs | The red arrow points out of the wall, the lip is beyond Grab Distance, the body faces away (Grab Angle), or Enabled is off. The Climber's Debug Draw says (in reach) when Try Grab would work. |
| Grabs as soon as I walk up | Auto Grab On Ground. Untick it to grab only by jumping or with Try Grab. |
| Shimmying stops early | Width is shorter than the ledge. |
| Falls through the roof after pulling up | Climb Over Offset Z is far off. Read the console line and fix Z. |
| Stuck on top after pulling up | The feet land on the lip. Move Climb Over Offset Y further in. |
| Drifts while hanging | The graph still sends movement. Stop it on the grab signals, or untick Keep Collider. |
| Climbs down into the ground | The ladder's origin is at its foot but Height is not 0. |
| Move keys still work while climbing | Block Action Map is empty, or a menu already holds that map. |


### From code

| In the graph | In C++ |
| --- | --- |
| Try Grab | pClimber->TryGrab(), on CClimberComponent in Components/Climb.h |
| Climb Move | pClimber->ClimbMove(right, up) |
| Set Grab Distance | pClimber->SetGrabDistance(1.2f) |
| Set Climb Point Enabled | pPoint->SetClimbPointEnabled(false), on CClimbPointComponent |
| Ledge Grabbed and the other signals | Derive from IClimbListener and call ClimbSignals::AddListener(this) |

How to use them is in chapter 3.25, and every node and signal with its full C++ call in 6.11.

