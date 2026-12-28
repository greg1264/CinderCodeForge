# Draw debug lines without filling the memory
tags: debug draw, irenderauxgeom, drawline, lines, editor, memory, gizmo, box, sphere, colorb
about: One draw per rendered frame. In the editor updates go on while nothing is drawn.
status: from the user's own working code (Components/ProximityTrigger.cpp)
---
```cpp
IRenderAuxGeom* pAux = gEnv->pRenderer != nullptr ? gEnv->pRenderer->GetIRenderAuxGeom() : nullptr;
if (pAux == nullptr) return;                              // null while game mode is switching
const ColorB colour(40, 255, 80, 255);
pAux->DrawLine(a, colour, b, colour, 2.0f);
```

The buffer is only emptied when a frame is drawn. With another tab in front (Schematyc, an importer) the viewport stands still but updates go on: lines piled up until Sandbox ran out of memory (16 GB and more). So in the editor:

```cpp
bool DrawThisFrame(int& lastFrame)
{
	if (gEnv == nullptr || gEnv->pRenderer == nullptr) return false;
	if (gEnv->IsGameOrSimulation()) return true;          // game mode always draws
	const int frame = gEnv->pRenderer->GetFrameID(false);
	if (frame == lastFrame) return false;
	lastFrame = frame;
	return true;
}
```

- A line lives for one frame: draw it again on every frame.
- Behind a **Debug Draw** property, off by default.
