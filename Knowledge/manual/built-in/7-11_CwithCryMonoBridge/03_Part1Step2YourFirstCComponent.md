# 7.11 C# with CryMonoBridge: Part 1, Step 2: your first C# component
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: A C# component is a class that inherits EntityComponent.
status: reference (svfire manual v48)
---
### Part 1, Step 2: your first C# component
A C# component is a class that inherits EntityComponent. The bridge registers it with the engine automatically, and it shows in the editor's Add Component list like a C++ one. Save this as Assets/Scripts/SpinTest.cs:

```cpp
using CryEngine;
```

```cpp
namespace MyGame
{
    // Fixed GUID so saved levels keep working if you rename the class.
    // Make your own in Visual Studio: Tools > Create GUID.
    [EntityComponent(Name = "Spin Test", Category = "MyGame",
        Guid = "6C1B9A52-3E4F-4B8A-9D21-7F0E5A3C8B14")]
    public class SpinTest : EntityComponent
    {
        private float _speed = 90f;
```

```cpp
        // Shows in the Properties panel.
        [EntityProperty(EntityPropertyType.Primitive, "Degrees per second")]
        public float Speed { get { return _speed; } set { _speed = value; } }
```

```cpp
        // Runs once when game mode starts (Ctrl+G in the editor).
        protected override void OnGameplayStart()
        {
            Log.Always("SpinTest started on " + Entity.Name);
        }
```

```cpp
        // Runs every frame during gameplay.
        protected override void OnUpdate(float frameTime)
        {
            float radians = MathHelpers.DegreesToRadians(_speed * frameTime);
            Entity.Rotation = Entity.Rotation * Quaternion.CreateRotationZ(radians);
```

```cpp
            if (Input.KeyDown(KeyId.Space))
            {
                Log.Always("Space pressed");
            }
        }
    }
}
```
Like a C++ component's, the Guid is best never changed once levels use the component. If one has to change, right-click the project's .cryproject file and run Generate/repair metadata.
To test it:
1. Run mono_reload (or restart Sandbox). 2. Place any entity, click Add Component, and pick MyGame > Spin Test. 3. Press Ctrl+G. The entity spins, and the Console logs the start message.
Other hooks you can override (from EntityComponent.cs): OnInitialize, OnRemove, OnCollision, OnPrePhysicsUpdate, OnTransformChanged, OnEditorUpdate, and the area enter and leave events.
The C# in this chapter uses older syntax, because the editor's built-in compiler may not accept newer syntax.
