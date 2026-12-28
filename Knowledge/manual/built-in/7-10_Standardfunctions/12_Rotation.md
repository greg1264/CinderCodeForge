# 7.10 Standard functions: Rotation
tags: standard, functions, built-in, svfire, manual, cryengine
about: Rotation: Node and pins, Multiply, CreateFromAngles3, CreateFromAngles, CreateFromAnglesInDegrees, CreateFromAnglesInRadians, ToAngles
status: reference (svfire manual v48)
---
### Rotation

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Multiply** ['m', 'In: A, B'] ['m', 'Out: Result'] | Multiply A by B. |
| **CreateFromAngles3** ['m', 'In: Angles'] ['m', 'Out: Result'] | Create rotation. |
| **CreateFromAngles** ['m', 'In: X, Y, Z'] ['m', 'Out: Result'] | Create rotation. |
| **CreateFromAnglesInDegrees** ['m', 'In: X, Y, Z'] ['m', 'Out: Result'] | Create rotation. |
| **CreateFromAnglesInRadians** ['m', 'In: X, Y, Z'] ['m', 'Out: Result'] | Create rotation. |
| **ToAngles** ['m', 'In: Input'] ['m', 'Out: X, Y, Z'] | Get angles from rotation. |
| **ToAnglesInRadians** ['m', 'In: Input'] ['m', 'Out: X, Y, Z'] | Get angles in radians from rotation. |
| **ToAnglesInDegrees** ['m', 'In: Input'] ['m', 'Out: X, Y, Z'] | Get angles in degrees from rotation. |
| **ToAngles3** ['m', 'In: Input'] ['m', 'Out: Angles'] | Get angles from rotation. |
| **Look** ['m', 'In: Forward, Up'] ['m', 'Out: Output'] | Create rotation from two direction vectors. |
| **ToVector3** ['m', 'In: Input'] ['m', 'Out: Right, Forward, Up'] | Convert rotation to three direction vectors. |
| **TransformVector3** ['m', 'In: Rotation, Vector'] ['m', 'Out: Output'] | Use rotation to transform vector. |
| **ToString** ['m', 'In: Input'] ['m', 'Out: Output'] | Convert rotation to string. |
