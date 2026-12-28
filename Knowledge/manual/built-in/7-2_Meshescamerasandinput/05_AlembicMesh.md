# 7.2 Meshes, cameras and input: Alembic Mesh
tags: meshes, cameras, and, input, built-in, svfire, manual, cryengine
about: A component containing an alembic mesh.
status: reference (svfire manual v48)
---
### Alembic Mesh
A component containing an alembic mesh.
**C++:** Cry::DefaultComponents::CAlembicComponent, in <DefaultComponents/Geometry/AlembicComponent.h>.

| Property | What it sets |
| --- | --- |
| File | Determines the geom cache file (abc / cbc) to load. |
| Speed | Determines the play speed of the animation. |
| Material | Specifies the override material for the selected object. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: Enable'] | Enables playback of the alembic component. |
|  |  |
| **SetLooping** ['m', 'In: Loop'] | Makes the alembic component loop playback. |
|  |  |
| **IsLooping** ['m', 'Out: Looping'] | Is the alembic component looping playback?. |
|  |  |
| **SetPlaybackTime** ['m', 'In: Time'] | Skips to a certain time in the animation. |
|  |  |
| **GetPlaybackTime** ['m', 'Out: Time'] | Gets the current playback time. |
|  |  |
| **Play** ['m', 'No pins'] | Plays the alembic animation. |
|  |  |
| **Pause** ['m', 'No pins'] | Pauses the alembic animation. |
|  |  |
| **Stop** ['m', 'No pins'] | Stops the alembic animation. |
|  |  |
