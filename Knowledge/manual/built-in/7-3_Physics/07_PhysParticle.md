# 7.3 Physics: PhysParticle
tags: physics, built-in, svfire, manual, cryengine
about: Physicalizes the entity as a particle.
status: reference (svfire manual v48)
---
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
