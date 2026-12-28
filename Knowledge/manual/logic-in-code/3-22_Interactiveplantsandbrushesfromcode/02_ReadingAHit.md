# 3.22 Interactive plants and brushes from code: Reading a hit
tags: interactive, plants, and, brushes, from, code, logic-in-code, svfire, manual, cryengine
about: Reading a hit (3.22 Interactive plants and brushes from code)
status: reference (svfire manual v48)
---
### Reading a hit

```cpp
// What is under the crosshair? Negative X and Y mean the viewport centre.
CScreenRaycastComponent* pRaycast = pPlayer->GetComponent<CScreenRaycastComponent>();
if (pRaycast != nullptr)
{
    Vec3 position, normal;
    Schematyc::ExplicitEntityId hit;
    Schematyc::CSharedString name;
    float distance = 0.0f;
    bool worldHit = false;
    if (pRaycast->RaycastFromScreen(-1.0f, -1.0f, 5.0f, position, normal,
                                    hit, name, distance, worldHit))
    {
        // sorrel, tree, door ... empty for plain world geometry
        const Schematyc::CSharedString type = pRaycast->GetLastHitType();
```

```cpp
        Schematyc::CSharedString model, path;
        int32 group = -1;
        bool usable = false;
        if (pRaycast->GetLastHitVegetation(model, group, path, usable))
        {
            // a plant: model is mv_garden_sorrel, usable means interactive
        }
    }
}
```
