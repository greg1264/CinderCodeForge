# Debug drawing (lines, shapes) and the editor memory trap
tags: debug draw, draw line, drawline, aux geom, auxgeom, irenderauxgeom, getirenderauxgeom, draw sphere, draw box, visualize, gizmo, debug lines, colorb
about: Draw lines and shapes in the viewport for debugging, safely in the editor.
status: built and working in svfire (Components/ProximityTrigger.cpp (svfire, built and working), trimmed)
---
- gEnv->pRenderer->GetIRenderAuxGeom() can be NULL during game mode transitions: always check.
- In the editor, entity updates keep coming when the viewport isn't rendering (another full tab in front). Drawing every update then piles up lines until Sandbox runs out of memory (16 GB+). Draw at most once per RENDERED frame (frame id check below).
- DrawLine(from, colour, to, colour, thickness). Positions are world space: use GetWorldTM().TransformPoint(local).
- Show it in the editor always, in game only when a Debug Draw property is on.

```cpp
namespace ProximityTriggerDetail
{
bool InGame()
{
    return gEnv != nullptr && gEnv->IsGameOrSimulation();
}

bool DrawThisFrame(int& lastFrame)
{
    if (gEnv == nullptr || gEnv->pRenderer == nullptr)
    {
        return false;
    }
    if (gEnv->IsGameOrSimulation())
    {
        return true;
    }
    const int frame = gEnv->pRenderer->GetFrameID(false);
    if (frame == lastFrame)
    {
        return false;
    }
    lastFrame = frame;
    return true;
}

IRenderAuxGeom* AuxGeom()
{
    // Can be null during game mode transitions.
    return (gEnv != nullptr && gEnv->pRenderer != nullptr) ? gEnv->pRenderer->GetIRenderAuxGeom() : nullptr;
}
}

// in ProcessEvent, Update:
const bool inGame = ProximityTriggerDetail::InGame();
if ((!inGame || m_debugDraw) && ProximityTriggerDetail::DrawThisFrame(m_lastDrawFrame))
{
    DebugDraw(inGame);
}

// drawing a box
IRenderAuxGeom* pAux = ProximityTriggerDetail::AuxGeom();
if (pAux == nullptr) return;
ColorB colour(255, 220, 0, 255);
const Matrix34 frame = m_pEntity->GetWorldTM();
const Vec3 h = m_size * 0.5f;
Vec3 corners[8];
for (int i = 0; i < 8; ++i)
{
    const Vec3 local(i & 1 ? h.x : -h.x, i & 2 ? h.y : -h.y, i & 4 ? h.z : -h.z);
    corners[i] = frame.TransformPoint(m_offset + local);
}
static const int edges[12][2] = {
    { 0, 1 }, { 2, 3 }, { 4, 5 }, { 6, 7 },   // along X
    { 0, 2 }, { 1, 3 }, { 4, 6 }, { 5, 7 },   // along Y
    { 0, 4 }, { 1, 5 }, { 2, 6 }, { 3, 7 } }; // along Z
for (const auto& edge : edges)
{
    pAux->DrawLine(corners[edge[0]], colour, corners[edge[1]], colour, 2.0f);
}
```
