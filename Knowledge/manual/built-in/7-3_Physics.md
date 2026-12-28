# 7.3 Physics
tags: physics, built-in, svfire, manual, cryengine
about: Bodies, colliders, ragdolls, cloth, physical particles, areas, water and thrusters.
status: reference (svfire manual v48)
---

# 7.3 Physics
Bodies, colliders, ragdolls, cloth, physical particles, areas, water and thrusters.

> **Quick start**
> 1. One physics owner per entity: Rigidbody for objects, Character Controller for walking characters.
> 2. Give it a shape: a Mesh with physics, or a Box, Capsule, Cylinder or Sphere Collider.
> 3. Rigidbody Type Static never moves; Rigid is simulated.
> 4. Push it with ApplyImpulse, or set SetVelocity; a character with AddVelocity or ChangeVelocity.
> 5. Collisions: tick Send Collision Signal, then use On Collision.


> **Tip**
> IsOnGround and AddVelocity on Character Controller are the jump: Add keeps the run speed, Set would replace it.


> **Common Mistake**
> Rigidbody and Character Controller on the same entity. They cannot share one; neither can Vehicle Physics or the physics Area with them.


### It works if…

**It works if…**
- The object falls, rests and collides as expected in game mode.
- On Collision fires once Send Collision Signal is ticked.

*Every setting and node is on the next pages: "7.3 Physics: in detail".*

## 7.3 Physics: in detail

### Rigidbody
Creates a physical representation of the entity: static, or rigid and simulated. (one per entity) Cannot share an entity with Character Controller, Vehicle Physics or Area. Works with Mesh on the same entity.
**C++:** Cry::DefaultComponents::CRigidBodyComponent, in <DefaultComponents/Physics/RigidBodyComponent.h>.

| Property | What it sets |
| --- | --- |
| Network Synced | Syncs the physical entity over the network, and keeps it in sync with the server. |
| Enabled by Default | Whether the component is enabled by default. |
| Resting | If resting is enabled the object will only start to be simulated if it was hit by something else. |
| Type | Type of physicalized object to create. Choices: Static, Rigid. |
| Send Collision Signal | Whether or not this component should listen for collisions and report them. |
| Buoyancy Parameters | Fluid behavior related to this entity. Inside: Damping, Density, Resistance. |
| Simulation Parameters | Parameters related to the simulation of this entity. Inside: Maximum Time Step, Sleep Speed, Damping. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: enable'] | Enables the physical collider. |
|  |  |
| **IsEnabled** ['m', 'Out: enabled'] | Checks if the physical collider is enabled. |
|  |  |
| **SetVelocity** ['m', 'In: velocity, part id'] | Set Entity Velocity. |
|  |  |
| **GetVelocity** ['m', 'In: part id'] ['m', 'Out: velocity'] | Get Entity Velocity. |
|  |  |
| **SetAngularVelocity** ['m', 'In: angular velocity, part id'] | Set Entity Angular Velocity. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GetAngularVelocity** ['m', 'In: part id'] ['m', 'Out: angular velocity'] | Get Entity Angular Velocity. |
|  |  |
| **ApplyImpulse** ['m', 'In: Force, Point, Part Id'] | Applies an impulse to the physics object. |
|  |  |
| **ApplyAngularImpulse** ['m', 'In: Force, Part Id'] | Applies an angular impulse to the physics object. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **On Collision** ['m', 'Pins: OtherEntityId, SurfaceType'] | Sent when the entity collided with another object. |


### Character Controller
Functionality for a standard FPS / TPS style walking character. (one per entity) Cannot share an entity with Rigidbody, Vehicle Physics or Area.
**C++:** Cry::DefaultComponents::CCharacterControllerComponent, in <DefaultComponents/Physics/CharacterControllerComponent.h>.

| Property | What it sets |
| --- | --- |
| Network Synced | Syncs the physical entity over the network, and keeps it in sync with the server. |
| Physics | Physical properties for the character. Inside: Mass, Collider Radius, Collider Height, Use Capsule, Ground Contact Epsilon, Send Collision Signal. |
| Movement | Movement properties for the character. Inside: Air Control Ratio, Air Resistance, Inertia Coefficient, Inertia Acceleration Coefficient, Maximum Climb Angle, Maximum Jump Angle, Minimum Angle For Slide, Minimum Angle For Fall, Maximum Surface Velocity. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **IsOnGround** ['m', 'Out: OnGround'] | Checks whether or not the character is on ground. |
|  |  |
| **GetGroundNormal** ['m', 'Out: Normal'] | Gets the latest ground normal, returns last ground normal if in air. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **IsWalking** ['m', 'Out: Walking'] | Checks whether or not the player is moving on ground. |
|  |  |
| **AddVelocity** ['m', 'In: Velocity'] | Adds velocity to that of the character. |
|  |  |
| **SetVelocity** ['m', 'In: Velocity'] | Overrides the character's velocity. |
|  |  |
| **ChangeVelocity** ['m', 'In: Velocity, Mode'] | Changes the character velocity using specified mode. |
|  |  |
| **GetMovementDirection** ['m', 'Out: Direction'] | Gets the direction the character is moving in. |
|  |  |
| **GetVelocity** ['m', 'Out: Velocity'] | Gets the character's velocity. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **On Collision** ['m', 'Pins: OtherEntityId, SurfaceType'] | Sent when the entity collided with another object. |


### Box Collider
Adds a box primitive to the physical entity, requires a Simple Physics or Character Controller component.
**C++:** Cry::DefaultComponents::CBoxPrimitiveComponent, in <DefaultComponents/Physics/BoxPrimitiveComponent.h>.

| Property | What it sets |
| --- | --- |
| Size | Size of the box. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |
| Surface Type | Surface type assigned to this object, determines its physical properties. |
| React to Collisions | Whether the part will react to collisions, or only report them. |


### Capsule Collider
Adds a capsule collider to the physical entity, requires a Simple Physics or Character Controller component.
**C++:** Cry::DefaultComponents::CCapsulePrimitiveComponent, in <DefaultComponents/Physics/CapsulePrimitiveComponent.h>.

| Property | What it sets |
| --- | --- |
| Radius | Radius of the capsule. |
| Height | Height of the capsule. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |
| Surface Type | Surface type assigned to this object, determines its physical properties. |
| React to Collisions | Whether the part will react to collisions, or only report them. |


### Cylinder Collider
Adds a cylinder collider to the physical entity, requires a Simple Physics or Character Controller component.
**C++:** Cry::DefaultComponents::CCylinderPrimitiveComponent, in <DefaultComponents/Physics/CylinderPrimitiveComponent.h>.

| Property | What it sets |
| --- | --- |
| Radius | Radius of the cylinder. |
| Height | Height of the cylinder. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |
| Surface Type | Surface type assigned to this object, determines its physical properties. |
| React to Collisions | Whether the part will react to collisions, or only report them. |


### Sphere Collider
Adds a sphere primitive to the physical entity, requires a Simple Physics or Character Controller component.
**C++:** Cry::DefaultComponents::CSpherePrimitiveComponent, in <DefaultComponents/Physics/SpherePrimitiveComponent.h>.

| Property | What it sets |
| --- | --- |
| Radius | Radius of the sphere. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |
| Surface Type | Surface type assigned to this object, determines its physical properties. |


| Property | What it sets |
| --- | --- |
| React to Collisions | Whether the part will react to collisions, or only report them. |


### Ragdoll
Physicalizes a single animated mesh or advanced animation component as a ragdoll. (one per entity) Cannot share an entity with Rigidbody, Character Controller, Vehicle Physics or Area. Works with Animated Mesh or Advanced Animations on the same entity.
**C++:** Cry::DefaultComponents::CRagdollComponent, in <DefaultComponents/Physics/RagdollComponent.h>.

| Property | What it sets |
| --- | --- |
| Network Synced | Syncs the physical entity over the network, and keeps it in sync with the server. |
| Resting | If resting is enabled the object will only start to be simulated if it was hit by something else. |
| Buoyancy Parameters | Fluid behavior related to this entity. |
| Simulation Parameters | Parameters related to the simulation of this entity. |
| Stiffness | If >0, allows ragdoll to play animations by applying torques at joints. |
| Extra Stiff Mode | Much more stable with high stiffness values, but uses the same stiffness for playing animation and enforcing locked axes/limits. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: enable'] | Enables the physical collider. |
|  |  |
| **IsEnabled** ['m', 'Out: enabled'] | Checks if the physical collider is enabled. |
|  |  |
| **SetVelocity** ['m', 'In: velocity, part id'] | Set Entity Velocity. |
|  |  |
| **GetVelocity** ['m', 'In: part id'] ['m', 'Out: velocity'] | Get Entity Velocity. |
|  |  |
| **SetAngularVelocity** ['m', 'In: angular velocity, part id'] | Set Entity Angular Velocity. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GetAngularVelocity** ['m', 'In: part id'] ['m', 'Out: angular velocity'] | Get Entity Angular Velocity. |
|  |  |
| **ApplyImpulse** ['m', 'In: Force, Point, Part Id'] | Applies an impulse to the physics object. |
|  |  |
| **ApplyAngularImpulse** ['m', 'In: Force, Part Id'] | Applies an angular impulse to the physics object. |
|  |  |


### Cloth
Physicalizes mesh as cloth/soft object. (one per entity) Cannot share an entity with Character Controller, Vehicle Physics, Area or Rigidbody.
**C++:** Cry::DefaultComponents::CClothComponent, in <DefaultComponents/Physics/ClothComponent.h>.

| Property | What it sets |
| --- | --- |
| File | Determines the CGF to load. |
| Material | Specifies the override material for the selected object. |
| Cast Shadows | Sets whether the cloth will cast shadows. |
| Mass | Mass of the cloth object (only useful lighter than air closed objects). |
| Density | Density of cloth's vertices (only affects floating in water). Unlike rigid bodies, cloth can have independent mass and density settings. |
| Thickness | Thickness, used for collision detection. Every cloth vertex is surrounded with a colliding sphere with this radius. |
| Mass Decay | — |
| Friction | Friction at collision points. |
| Air Resistance | Sets how strongly cloth is affected by the wind. |
| Wind | Extra wind added to this cloth, on top of the global/physical areas. |
| Wind Variance | Adds random variance to the wind to make the cloth more flappy. |
| Pressure | Internal pressure for closed cloth. |
| Density Inside | — |
| Impulse Scale | Scales hit impulses applied to the cloth (to avoid excessive reaction). |
| Explosion Scale | Scales explosion impulses applied to the cloth (to avoid excessive reaction). |


| Property | What it sets |
| --- | --- |
| Simulation Parameters | Simulation parameters. Inside: Maximum Time Step, Sleep Speed, Damping. |
| Terrain Collisions | Enables collisions with the main terrain. |
| Static Collisions | Enables collisions with static objects. |
| Dynamic Collisions | Enables collisions with 'normal' physical object, i.e. rigid bodies, ragdolls, vehicles. |
| Player Collisions | Enables collisions with legacy-style players (PE_LIVING). |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **AttachToEntity** ['m', 'In: Target Entity, Entity Part Id'] | Adds a constraint, tying this component's physical entity to the specified entity. |
|  |  |


### PhysParticle
Physicalizes the entity as a particle. (one per entity) Cannot share an entity with Character Controller, Vehicle Physics, Area or Rigidbody.
**C++:** Cry::DefaultComponents::CPhysParticleComponent, in <DefaultComponents/Physics/ParticleComponent.h>.

| Property | What it sets |
| --- | --- |
| Mass | Particle's mass. |
| Size | 'Size' in the direction of movement. If particle is imagined as a sphere, 'size' is its diameter. |
| Thickness | Size along the normal when lying (can be different from size in the direction of movement). |
| Normal | Direction in the entity space that gets aligned with the surface normal when lying. |
| Roll Axis | Roll axis in the entity space. |
| Thrust | Acceleration in the direction movement. |
| Lift | Acceleration along the entity 'up' direction. |
| Gravity Scale | Particle's acceleration due to gravity = world gravity * this scale. |
| Water Gravity Scale | World gravity scaling coefficient when in water. |
| Air Resistance Scale | Scale to the global air resistance coefficient. |
| Water Resistance Scale | Scale to the global water resistance coefficient. |
| Bounce Speed Threshold | Minimal approach velocity (along the normal) that results in a bounce. |


| Property | What it sets |
| --- | --- |
| Sleep Threshold | Sends the particle to sleep if its speed falls below this threshold. |
| Awake | Particle is awake when the game starts. |
| Network Synced | Syncs the physical entity over the network, and keeps it in sync with the server. |
| Send Collision Signal | Whether or not this component should listen for collisions and report them. |
| Traceable | Particle is registered in the entity grid and can be seen by raytracing end entities-in-box queries. |
| Single Contact | Stops the particle after its first contact. |
| Constant Orientation | Particle never changes rotation on its own. |
| No Roll | Particle slides on the ground instead of rolling (which also triggers ground alignment along 'normal'). |
| No Spin | Particle doesn't spin when flying. |
| No Path Alignment | Particle doesn't align its (0,1,0) axis with the movement direction. |
| No Self Collisions | Doesn't collide with other particles with the same flag. |
| No Impulse | Particle doesn't add impulse on contact. |
| Surface Type | Particle's surface type (used for bounciness, friction, and particle effects). |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: enable'] | Enables the physical collider. |
|  |  |
| **IsEnabled** ['m', 'Out: enabled'] | Checks if the physical collider is enabled. |
|  |  |
| **SetVelocity** ['m', 'In: velocity'] | Set Entity Velocity. |
|  |  |
| **GetVelocity** ['m', 'Out: velocity'] | Get Entity Velocity. |
|  |  |
| **SetAngularVelocity** ['m', 'In: angular velocity'] | Set Entity Angular Velocity. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **On Collision** ['m', 'Pins: OtherEntityId, SurfaceType'] | Sent when the entity collided with another object. |


### Sample Rigidbody Actor
Very basic sample support for the new actor (walking rigid) entity in physics.
**C++:** Cry::DefaultComponents::CSampleActorComponent, in <DefaultComponents/Physics/SampleRigidbodyActorComponent.h>.

| Property | What it sets |
| --- | --- |
| Friction | Ground friction when standing still. |
| MinGroundMass | Only check ground colliders with this or higher masses. |
| LegStiffness | Leg stiffness. |
| SkelStiffness | Defines stiffness of the attached alive skeleton of animated mesh components. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetMoveVel** ['m', 'In: Velocity'] | Sets the desired movement velocity. |
|  |  |
| **GetMoveVel** ['m', 'Out: velocity'] | Get the desired movement velocity. |
|  |  |
| **Jump** ['m', 'In: Height'] | Requests jump to the specified height. |
|  |  |


### Area (physics)
A physical area: custom gravity and buoyancy inside a box, sphere, cylinder, capsule, mesh or spline shape.
(one per entity) Cannot share an entity with Character Controller, Vehicle Physics or Rigidbody.
**C++:** Cry::DefaultComponents::CAreaComponent, in <DefaultComponents/Physics/AreaComponent.h>.

| Property | What it sets |
| --- | --- |
| Type | Whether to apply custom gravity in this area. Choices: Box, Sphere, Cylinder, Capsule, Geometry, Spline(from AreaShape). |
| Shape Properties | Dimensions of the area. |
| Custom Gravity | Whether to apply custom gravity in this area. |
| Gravity | The gravity value to use. |
| Buoyancy Parameters | Fluid behavior of the area. Inside: Damping, Density, Resistance. |
| Uniform | Flow and/or gravity is uniform rather than based on the position relative to the shape. |
| Falloff Start | For non-uniform shapes, start of falloff (1 = shape boundary). |


### WaterVolume
The component attaches itself to a physicalized water volume on game start and allows changing some of its parameters dynamically. (one per entity)
**C++:** Cry::DefaultComponents::CWaterVolumeComponent, in <DefaultComponents/Physics/WaterVolumeComponent.h>.

| Property | What it sets |
| --- | --- |
| Attachment Distance | Distance around the component's origin that gets sampled for water volume attachment. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetDensity** ['m', 'In: Water Density'] | Sets water density for the volume. |
|  |  |
| **SetResistance** ['m', 'In: Water Resistance'] | Sets water resistance for the volume. |
|  |  |
| **SetFlow** ['m', 'In: Water Flow'] | Sets water flow vector for the volume. |
|  |  |
| **SetFixedVolume** ['m', 'In: Fixed Volume'] | Sets fixed volume of the water (used to procedurally fill vessel geometries). |
|  |  |


### Thruster
Allows for applying thrust on a specific point, requires a Simple Physics or Character Controller component.
**C++:** Cry::DefaultComponents::CThrusterComponent, in <DefaultComponents/Physics/ThrusterComponent.h>.

| Property | What it sets |
| --- | --- |
| Constant | Whether to continuously apply the thrust each frame. |
| Constant Thrust | The impulse to apply every frame if constant thrust is enabled. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **ApplySingleThrust** ['m', 'In: Impulse'] | Applies one impulse through the thruster. |
|  |  |
| **EnableConstantThrust** ['m', 'In: Enable'] | Enables automatically thrusting every frame. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **IsConstantThrustEnabled** ['m', 'Out: Enabled'] | Checks whether automatic thrust is on. |
|  |  |


### Local Grid
Creates a local simulation grid that allows entities to be attached to larger hosts but also be physically simulated within its local environment.
**C++:** Cry::DefaultComponents::CLocalGridComponent, in <DefaultComponents/Physics/LocalGridComponent.h>.

| Property | What it sets |
| --- | --- |
| Number Of Cells X | Number of cells in X dimension. |
| Number Of Cells Y | Number of cells in Y dimension. |
| Cell Size | Grid Cell Dimensions. |
| Height | Height of the grid area. |
| Acceleration Threshold | Minimal host acceleration that is applied to objects inside the grid. |


### VR Interaction
Allows for interacting with objects in VR, picking up things using the controllers.
**C++:** Cry::DefaultComponents::VirtualReality::CInteractionComponent, in <DefaultComponents/Physics/VirtualReality/VirtualRealityInteractionComponent.h>.

| Property | What it sets |
| --- | --- |
| Left Hand Model | — |
| Right Hand Model | — |
| Release On Hold Release | Whether to release the object when the key used to hold is released. |


